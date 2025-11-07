import { Component, signal } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import {ClienteComponent} from './cliente/cliente.component';

@Component({
  selector: 'app-root',
  imports: [RouterOutlet, ClienteComponent],
  templateUrl: './app.html',
  styleUrl: './app.css',
  standalone: true
})
export class App {
  protected readonly title = signal('PontualSystem');
}
