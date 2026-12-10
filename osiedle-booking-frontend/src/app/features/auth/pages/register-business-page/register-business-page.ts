import { Component } from '@angular/core';
import { RegisterPageComponent } from '../register-page/register-page';

@Component({
  selector: 'app-register-business-page',
  imports: [RegisterPageComponent],
  template: `<app-register-page [business]="true" submitLabel="Utwórz konto biznesowe" />`,
})
export class RegisterBusinessPageComponent {}
