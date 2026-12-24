import {
  AfterViewInit,
  Component,
  ElementRef,
  input,
  OnDestroy,
  output,
  ViewChild,
} from '@angular/core';

@Component({
  selector: 'app-dialog',
  templateUrl: './dialog.html',
  styleUrl: './dialog.scss',
})
export class Dialog implements AfterViewInit, OnDestroy {
  readonly title = input.required<string>();
  readonly dismiss = output<void>();
  @ViewChild('panel', { static: true }) private panel!: ElementRef<HTMLDialogElement>;
  private trigger: HTMLElement | null = null;

  ngAfterViewInit() {
    const dialog = this.panel.nativeElement;
    this.trigger = document.activeElement instanceof HTMLElement ? document.activeElement : null;
    dialog.showModal();
    dialog.querySelector('input')?.focus();
  }

  protected cancel(event: Event) {
    event.preventDefault();
    this.dismiss.emit();
  }

  protected trap(event: KeyboardEvent) {
    if (event.key !== 'Tab') return;
    const controls = this.panel.nativeElement.querySelectorAll<HTMLElement>(
      'button:enabled, a[href], input:enabled, select:enabled, textarea:enabled, [tabindex="0"]',
    );
    const first = controls[0];
    const last = controls[controls.length - 1];
    if (document.activeElement === (event.shiftKey ? first : last)) {
      event.preventDefault();
      (event.shiftKey ? last : first).focus();
    }
  }

  ngOnDestroy() {
    this.panel.nativeElement.close();
    if (this.trigger?.isConnected) this.trigger.focus();
  }
}
