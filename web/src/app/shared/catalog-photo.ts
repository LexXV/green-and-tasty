import { Component, input, linkedSignal } from '@angular/core';

@Component({
  selector: 'app-catalog-photo',
  template: `
    @if (url(); as src) {
      <img [src]="src" alt="" (error)="onError(src)" />
    }
  `,
  styles: `
    :host {
      display: block;
      position: relative;
      overflow: hidden;
      background: linear-gradient(120deg, #e1ebdd, #bfd6bb);
    }
    img {
      position: absolute;
      inset: 0;
      width: 100%;
      height: 100%;
      object-fit: cover;
    }
  `,
})
export class CatalogPhoto {
  readonly src = input.required<string | null>();
  readonly fallback = input('');
  protected readonly url = linkedSignal(() => this.src() || this.fallback());

  protected onError(failed: string) {
    this.url.set(failed === this.fallback() ? '' : this.fallback());
  }
}
