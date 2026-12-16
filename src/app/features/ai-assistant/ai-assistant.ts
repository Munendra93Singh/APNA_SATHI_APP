import { HttpErrorResponse } from '@angular/common/http';
import { Component, DestroyRef, OnDestroy, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { ApiService } from '../../core/services/api.service';
import { AppLanguage, LanguageService, TranslatePipe } from '../../core/services/language.service';

interface AssistantReply {
  intent: string;
  response: string;
  isMock: boolean;
  suggestedRoute: string | null;
  requiresConfirmation: boolean;
  actionRequestId: string | null;
  actionPreview: ActionPreview | null;
}

interface ActionPreview {
  id: string;
  kind: string;
  amount: number | null;
  person: string | null;
  category: string | null;
  dueAt: string | null;
  reminderTitle: string | null;
  date: string | null;
}

interface ChatMessage {
  id: number;
  role: 'user' | 'assistant';
  content: string;
  suggestedRoute?: string | null;
  requiresConfirmation?: boolean;
  actionRequestId?: string | null;
  actionPreview?: ActionPreview | null;
}

interface SpeechResultEvent {
  results: ArrayLike<ArrayLike<{ transcript: string; isFinal?: boolean }>>;
}

interface SpeechRecognitionLike {
  lang: string;
  interimResults: boolean;
  onresult: ((event: SpeechResultEvent) => void) | null;
  onstart: (() => void) | null;
  onerror: ((event: { error: string }) => void) | null;
  onend: (() => void) | null;
  start(): void;
  stop(): void;
}

interface SpeechRecognitionWindow extends Window {
  SpeechRecognition?: new () => SpeechRecognitionLike;
  webkitSpeechRecognition?: new () => SpeechRecognitionLike;
}

@Component({
  selector: 'app-ai-assistant',
  imports: [FormsModule, RouterLink, TranslatePipe],
  templateUrl: './ai-assistant.html',
  styleUrl: './ai-assistant.css',
})
export class AiAssistant implements OnDestroy {
  private readonly api = inject(ApiService);
  private readonly language = inject(LanguageService);
  private readonly route = inject(ActivatedRoute);
  private readonly destroyRef = inject(DestroyRef);
  private recognition: SpeechRecognitionLike | null = null;
  private nextMessageId = 1;

  readonly prompt = signal('');
  readonly messages = signal<ChatMessage[]>([]);
  readonly isSending = signal(false);
  readonly isListening = signal(false);
  readonly voiceState = signal<'idle' | 'listening' | 'processing' | 'speaking' | 'error'>('idle');
  readonly errorMessage = signal('');
  readonly editingActionId = signal<string | null>(null);
  readonly editAmount = signal<number | null>(null);
  readonly editPerson = signal('');
  readonly editCategory = signal('');
  readonly editDate = signal('');
  readonly editReminderTitle = signal('');

  readonly suggestions = [
    'My expenses this month',
    'Mandi prices',
    "Today's weather",
    'Find local jobs',
    'Government schemes',
  ];

  constructor() {
    const suggestedPrompt = this.route.snapshot.queryParamMap.get('prompt');
    if (suggestedPrompt) this.prompt.set(suggestedPrompt.slice(0, 500));

    const speechWindow = window as SpeechRecognitionWindow;
    const SpeechRecognition = speechWindow.SpeechRecognition ?? speechWindow.webkitSpeechRecognition;
    if (SpeechRecognition) {
      this.recognition = new SpeechRecognition();
      this.recognition.interimResults = false;
      this.recognition.onstart = () => {
        this.isListening.set(true);
        this.voiceState.set('listening');
      };
      this.recognition.onresult = (event) => {
        const transcript = Array.from(event.results).map((result) => result[0]?.transcript ?? '').join(' ').trim();
        if (transcript) this.prompt.set(transcript);
      };
      this.recognition.onerror = (event) => {
        this.isListening.set(false);
        this.voiceState.set('error');
        this.errorMessage.set(event.error === 'not-allowed'
          ? 'Microphone permission was denied. You can still type your question.'
          : 'Voice input stopped. Please try again or type your question.');
      };
      this.recognition.onend = () => {
        this.isListening.set(false);
        if (this.voiceState() === 'listening') this.voiceState.set('idle');
      };
    }
  }

  get currentLanguage(): AppLanguage {
    return this.language.currentLanguage();
  }

  get voiceSupported(): boolean {
    return this.recognition !== null;
  }

  useSuggestion(suggestion: string): void {
    this.prompt.set(suggestion);
    this.send();
  }

  startListening(): void {
    if (!this.recognition || this.isListening()) return;
    this.errorMessage.set('');
    this.recognition.lang = this.currentLanguage === 'hi' ? 'hi-IN' : 'en-IN';
    this.isListening.set(true);
    this.voiceState.set('listening');
    try {
      this.recognition.start();
    } catch (error) {
      this.isListening.set(false);
      this.voiceState.set('error');
      if (error instanceof DOMException && error.name === 'InvalidStateError') {
        this.errorMessage.set('Voice input is already active. Please finish or try again.');
        return;
      }
      if (error instanceof DOMException && error.name === 'NotAllowedError') {
        this.errorMessage.set('Microphone permission was denied. You can still type your question.');
        return;
      }
      throw error;
    }
  }

  send(): void {
    const message = this.prompt().trim();
    if (!message || this.isSending()) return;

    this.prompt.set('');
    this.errorMessage.set('');
    this.messages.update((items) => [...items, {
      id: this.nextMessageId++,
      role: 'user',
      content: message,
    }]);
    this.isSending.set(true);
    this.voiceState.set('processing');

    this.api.post<AssistantReply>('assistant/messages', {
      prompt: message,
      language: this.currentLanguage,
    }).pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: (result) => {
        this.messages.update((items) => [...items, {
          id: this.nextMessageId++,
          role: 'assistant',
          content: result.data.response,
          suggestedRoute: result.data.suggestedRoute,
          requiresConfirmation: result.data.requiresConfirmation,
          actionRequestId: result.data.actionRequestId,
          actionPreview: result.data.actionPreview,
        }]);
        this.isSending.set(false);
        this.voiceState.set('idle');
      },
      error: (error: HttpErrorResponse) => {
        this.errorMessage.set(error.status === 401
          ? 'Please sign in again to use your private assistant.'
          : 'The assistant could not reach the server. Your message was not saved; please try again.');
        this.isSending.set(false);
        this.voiceState.set('error');
      },
    });
  }

  speak(message: string): void {
    if (!('speechSynthesis' in window)) {
      this.errorMessage.set('Speech playback is not supported in this browser.');
      return;
    }
    window.speechSynthesis.cancel();
    const utterance = new SpeechSynthesisUtterance(message);
    utterance.lang = this.currentLanguage === 'hi' ? 'hi-IN' : 'en-IN';
    this.voiceState.set('speaking');
    utterance.onend = () => this.voiceState.set('idle');
    utterance.onerror = () => {
      this.voiceState.set('error');
      this.errorMessage.set('Speech playback failed. You can read the message instead.');
    };
    window.speechSynthesis.speak(utterance);
  }

  clearConversation(): void {
    this.messages.set([]);
    this.errorMessage.set('');
    if ('speechSynthesis' in window) window.speechSynthesis.cancel();
  }

  respondToAction(message: ChatMessage, approved: boolean): void {
    if (!message.actionRequestId || this.isSending()) return;
    this.isSending.set(true);
    this.api.post<null>(`assistant/actions/${message.actionRequestId}/approve`, { approved })
      .pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
        next: (result) => {
          this.messages.update(items => [...items, {
            id: this.nextMessageId++,
            role: 'assistant',
            content: result.message,
          }]);
          message.requiresConfirmation = false;
          this.messages.update(items => [...items]);
          this.isSending.set(false);
        },
        error: (error: HttpErrorResponse) => {
          this.errorMessage.set(error.error?.errors?.join(' ') || 'Could not process the action. Please try again.');
          this.isSending.set(false);
        }
      });
  }

  beginEdit(message: ChatMessage): void {
    const preview = message.actionPreview;
    if (!preview) return;
    this.editingActionId.set(message.actionRequestId ?? null);
    this.editAmount.set(preview.amount);
    this.editPerson.set(preview.person ?? '');
    this.editCategory.set(preview.category ?? '');
    this.editDate.set(this.toLocalDateTime(preview.date ?? preview.dueAt));
    this.editReminderTitle.set(preview.reminderTitle ?? '');
    this.errorMessage.set('');
  }

  saveEditedAction(message: ChatMessage): void {
    if (!message.actionRequestId || this.isSending()) return;
    const localDate = this.editDate();
    const date = localDate ? new Date(localDate).toISOString() : null;
    this.isSending.set(true);
    this.api.put<ActionPreview>(`assistant/actions/${message.actionRequestId}`, {
      amount: this.editAmount(),
      person: this.editPerson() || null,
      category: this.editCategory() || null,
      dueAt: date,
      occurredAt: date,
      reminderTitle: this.editReminderTitle() || null,
    }).pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: result => {
        message.actionPreview = result.data;
        this.messages.update(items => [...items]);
        this.editingActionId.set(null);
        this.isSending.set(false);
      },
      error: (error: HttpErrorResponse) => {
        this.errorMessage.set(error.error?.errors?.join(' ') || 'Could not update the action. Please check the details.');
        this.isSending.set(false);
      }
    });
  }

  setEditAmount(event: Event): void {
    const value = Number((event.currentTarget as HTMLInputElement).value);
    this.editAmount.set(Number.isFinite(value) ? value : null);
  }

  setEditPerson(event: Event): void {
    this.editPerson.set((event.currentTarget as HTMLInputElement).value);
  }

  setEditCategory(event: Event): void {
    this.editCategory.set((event.currentTarget as HTMLInputElement).value);
  }

  setEditDate(event: Event): void {
    this.editDate.set((event.currentTarget as HTMLInputElement).value);
  }

  setEditReminderTitle(event: Event): void {
    this.editReminderTitle.set((event.currentTarget as HTMLInputElement).value);
  }

  formatPreviewDate(value: string | null | undefined): string {
    return value ? new Date(value).toLocaleString(this.currentLanguage === 'hi' ? 'hi-IN' : 'en-IN') : '—';
  }

  private toLocalDateTime(value: string | null): string {
    if (!value) return '';
    const date = new Date(value);
    const offset = date.getTimezoneOffset() * 60000;
    return new Date(date.getTime() - offset).toISOString().slice(0, 16);
  }

  ngOnDestroy(): void {
    this.recognition?.stop();
    if ('speechSynthesis' in window) window.speechSynthesis.cancel();
  }
}
