import { action, openAccountApp, visible, visibleDialog } from '../../core/account-fixture.spec';

describe('Sign In keyboard access', () => {
  it('VISUAL-U0-DIALOG-FOCUS sets initial focus inside and restores it on dismissal', async () => {
    const page = await openAccountApp('/main');
    const trigger = action(page.header, /^Sign In$/i);
    trigger.focus();
    expect(document.activeElement === trigger).toBeTrue();
    const enter = new KeyboardEvent('keydown', { key: 'Enter', bubbles: true, cancelable: true });
    // Synthetic events do not perform the browser's native activation.
    if (trigger.dispatchEvent(enter)) trigger.click();
    await page.render();
    const dialog = page.dialog;
    expect(dialog.contains(document.activeElement)).toBeTrue();
    expect(visible(document.activeElement as HTMLElement)).toBeTrue();
    // Native activation and Tab/Shift+Tab traversal require the U0 keyboard procedure.
    const backdrops = document.querySelectorAll<HTMLElement>('[class*="backdrop"], [data-backdrop]');
    for (const backdrop of Array.from(backdrops)) {
      if (!dialog.contains(backdrop)) expect(backdrop.tabIndex).toBeLessThan(0);
    }
    await page.click(/close|dismiss/i, dialog);
    expect(visibleDialog()).toBeUndefined();
    expect(page.router.url).toBe('/main');
    expect(document.activeElement === action(page.header, /^Sign In$/i)).toBeTrue();
  });
});
