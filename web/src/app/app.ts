import { Component, inject } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { AccountSession } from './core/account-session';
import { Header } from './shared/header/header';

@Component({
  selector: 'app-root',
  imports: [RouterOutlet, Header],
  templateUrl: './app.html',
  styleUrl: './app.scss',
})
export class App {
  protected readonly session = inject(AccountSession);
}
