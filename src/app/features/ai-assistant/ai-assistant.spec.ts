import { provideZonelessChangeDetection } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { provideRouter } from '@angular/router';
import { AiAssistant } from './ai-assistant';
import { environment } from '../../../environments/environment';

describe('AiAssistant', () => {
  let http: HttpTestingController;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AiAssistant],
      providers: [provideZonelessChangeDetection(), provideRouter([]), provideHttpClient(), provideHttpClientTesting()],
    }).compileComponents();
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => http.verify());

  it('sends a typed message to the backend and displays its mock response', () => {
    const fixture = TestBed.createComponent(AiAssistant);
    const assistant = fixture.componentInstance;
    assistant.prompt.set('My expenses this month');
    assistant.send();

    const request = http.expectOne(`${environment.apiUrl}/assistant/messages`);
    expect(request.request.body).toEqual({ prompt: 'My expenses this month', language: 'hi' });
    request.flush({
      success: true,
      message: 'Mock assistant response',
      data: { intent: 'finance_summary', response: 'No transactions recorded.', isMock: true, suggestedRoute: '/household' },
      errors: [],
    });

    expect(assistant.messages().map((message) => message.content)).toEqual([
      'My expenses this month',
      'No transactions recorded.',
    ]);
  });

  it('shows an explicit server error rather than inventing a reply', () => {
    const fixture = TestBed.createComponent(AiAssistant);
    const assistant = fixture.componentInstance;
    assistant.prompt.set('What is the weather?');
    assistant.send();
    http.expectOne(`${environment.apiUrl}/assistant/messages`).flush('Unavailable', {
      status: 503,
      statusText: 'Service Unavailable',
    });

    expect(assistant.errorMessage()).toContain('could not reach the server');
    expect(assistant.messages().some((message) => message.role === 'assistant')).toBeFalse();
  });
});
