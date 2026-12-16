import { Component } from '@angular/core';
import { TranslatePipe } from '../../core/services/language.service';

@Component({
  selector: 'app-footer',
  imports: [TranslatePipe],
  templateUrl: './footer.html',
  styleUrl: './footer.css',
})
export class Footer {

}
