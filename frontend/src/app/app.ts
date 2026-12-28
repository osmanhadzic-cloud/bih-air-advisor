import { Component, computed, inject } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { Health, HealthState } from './health';

const MESSAGES: Record<HealthState, string> = {
  checking: 'Checking…',
  healthy: 'Healthy',
  'database-unavailable': 'Database unavailable',
  'api-unavailable': 'API unavailable',
};

@Component({
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App {
  private readonly state = toSignal(inject(Health).check(), {
    initialValue: 'checking' as HealthState,
  });
  protected readonly message = computed(() => MESSAGES[this.state()]);
}
