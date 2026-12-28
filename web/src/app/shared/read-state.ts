import { HttpErrorResponse } from '@angular/common/http';
import { Component, DestroyRef, inject, input, signal } from '@angular/core';
import { Observable, Subscription } from 'rxjs';

// One independent read per section. A new selection cancels the previous request.
// HttpClient observables are cold, so retry repeats the exact last request.
export class ReadState<T> {
  readonly value = signal<T | null>(null);
  readonly error = signal<HttpErrorResponse | null>(null);
  private active?: Subscription;
  private request?: Observable<T>;

  constructor(initial?: Observable<T>) {
    inject(DestroyRef).onDestroy(() => this.active?.unsubscribe());
    if (initial) this.load(initial);
  }

  load(request: Observable<T>) {
    this.clear();
    this.request = request;
    this.active = request.subscribe({
      next: (value) => this.value.set(value),
      error: (error) => this.error.set(error),
    });
  }

  clear() {
    this.active?.unsubscribe();
    this.request = undefined;
    this.value.set(null);
    this.error.set(null);
  }

  retry() {
    if (this.request) this.load(this.request);
  }
}

@Component({
  selector: 'app-read-status',
  template: `
    @if (read().error(); as error) {
      @if (error.status === 404 && missing()) {
        <p role="alert">{{ missing() }}</p>
      } @else {
        <div role="alert">
          <span>Could not load {{ label() }}.</span>
          <button type="button" class="link" (click)="read().retry()">Try again</button>
        </div>
      }
    } @else {
      <div role="status">
        <span class="visually-hidden">Loading {{ label() }}</span>
        <div
          class="skeletons"
          aria-hidden="true"
          [class.locations]="layout() === 'locations'"
          [class.dishes]="layout() === 'dishes'"
        >
          @for (card of cards[layout()]; track card) {
            <div class="skeleton"></div>
          }
        </div>
      </div>
    }
  `,
  styles: `
    [role='alert'] {
      display: flex;
      align-items: center;
      gap: 16px;
      color: var(--error);
      flex-wrap: wrap;
    }
    button {
      min-height: 44px;
    }
    .skeletons {
      display: grid;
      gap: clamp(12px, 2vw, 24px);
    }
    .dishes {
      grid-template-columns: repeat(4, 1fr);
    }
    .locations {
      grid-template-columns: repeat(3, 1fr);
    }
    .skeleton {
      min-height: 128px;
      border-radius: 24px;
      background: linear-gradient(110deg, #e4e9dc 20%, #edf1e9 45%, #e4e9dc 70%);
      background-size: 250% 100%;
    }
    .dishes .skeleton,
    .locations .skeleton {
      min-height: clamp(192px, 24vw, 330px);
    }
    @media (max-width: 768px) {
      .dishes {
        grid-template-columns: repeat(2, 1fr);
      }
      .locations {
        grid-template-columns: 1fr;
      }
    }
    @media (prefers-reduced-motion: no-preference) {
      .skeleton {
        animation: shimmer 2s infinite linear;
      }
    }
    @keyframes shimmer {
      from {
        background-position: 100% 0;
      }
      to {
        background-position: -70% 0;
      }
    }
  `,
})
export class ReadStatus {
  readonly read = input.required<ReadState<unknown>>();
  readonly label = input.required<string>();
  readonly missing = input<string>();
  readonly layout = input<'locations' | 'dishes' | 'single'>('single');
  protected readonly cards = { locations: [1, 2, 3], dishes: [1, 2, 3, 4], single: [1] };
}
