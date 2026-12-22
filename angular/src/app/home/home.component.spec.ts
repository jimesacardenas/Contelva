import { AuthService, LocalizationPipe } from '@abp/ng.core';
import { Pipe, PipeTransform } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { HomeComponent } from './home.component';

@Pipe({ name: 'abpLocalization' })
class FakeLocalizationPipe implements PipeTransform {
  transform(key: string): string {
    return key;
  }
}

describe('HomeComponent', () => {
  const navigateToLogin = vi.fn();

  function render(isAuthenticated: boolean): HTMLElement {
    TestBed.configureTestingModule({
      imports: [HomeComponent],
      providers: [{ provide: AuthService, useValue: { isAuthenticated, navigateToLogin } }],
    }).overrideComponent(HomeComponent, {
      remove: { imports: [LocalizationPipe] },
      add: { imports: [FakeLocalizationPipe] },
    });
    const fixture = TestBed.createComponent(HomeComponent);
    fixture.detectChanges();
    return fixture.nativeElement;
  }

  it('sends a visitor to the login page', () => {
    render(false).querySelector('button')!.click();

    expect(navigateToLogin).toHaveBeenCalledOnce();
  });

  it('hides the login button once signed in', () => {
    const page = render(true);

    expect(page.querySelector('button')).toBeNull();
    expect(page.textContent).toContain('::Home:LoggedIn');
  });
});
