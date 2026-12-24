import {
  afterNextRender,
  Component,
  ElementRef,
  inject,
  Injector,
  input,
  output,
  signal,
  viewChild,
} from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { NavigationStart, Router, RouterLink, RouterLinkActive } from '@angular/router';
import type { User } from '../../core/account-session';

@Component({
  selector: 'app-header',
  imports: [RouterLink, RouterLinkActive],
  templateUrl: './header.html',
  styleUrl: './header.scss',
  host: {
    '(document:click)': 'closeOutside($event)',
    '(keydown.escape)': 'closeMenus()',
  },
})
export class Header {
  readonly user = input<User | null>(null);
  readonly signOut = output<void>();
  protected readonly expanded = signal(false);
  protected readonly accountOpen = signal(false);
  private readonly injector = inject(Injector);
  private readonly account = viewChild<ElementRef<HTMLElement>>('account');
  private readonly accountButton = viewChild<ElementRef<HTMLButtonElement>>('accountButton');
  private readonly navButton = viewChild.required<ElementRef<HTMLButtonElement>>('navButton');
  private readonly navClose = viewChild.required<ElementRef<HTMLButtonElement>>('navClose');

  constructor() {
    inject(Router)
      .events.pipe(takeUntilDestroyed())
      .subscribe((event) => {
        if (event instanceof NavigationStart) {
          this.expanded.set(false);
          this.accountOpen.set(false);
        }
      });
  }

  protected openNavigation() {
    this.accountOpen.set(false);
    this.expanded.set(true);
    afterNextRender(() => this.navClose().nativeElement.focus(), { injector: this.injector });
  }

  protected cycleNavigation(event: KeyboardEvent) {
    if (!this.expanded() || event.key !== 'Tab') return;
    const nav = event.currentTarget as HTMLElement;
    const last = nav.querySelector<HTMLElement>('a:last-of-type');
    const first = this.navClose().nativeElement;
    if (last && event.target === (event.shiftKey ? first : last)) {
      event.preventDefault();
      (event.shiftKey ? last : first).focus();
    }
  }

  protected closeOutside(event: Event) {
    if (!this.account()?.nativeElement.contains(event.target as Node)) {
      this.accountOpen.set(false);
    }
  }

  protected closeMenus() {
    if (this.accountOpen()) this.accountButton()?.nativeElement.focus();
    if (this.expanded()) this.navButton().nativeElement.focus();
    this.expanded.set(false);
    this.accountOpen.set(false);
  }
}
