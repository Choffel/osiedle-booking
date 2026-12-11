import { Component } from '@angular/core';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter, Router } from '@angular/router';
import { SalonSettingsPageComponent } from './salon-settings-page';

@Component({ template: '' })
class SettingsRouteStub {}

describe('SalonSettingsPageComponent', () => {
  let fixture: ComponentFixture<SalonSettingsPageComponent>;
  let component: SalonSettingsPageComponent;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [SalonSettingsPageComponent],
      providers: [
        provideRouter([
          { path: 'business/settings', component: SettingsRouteStub },
          { path: 'business/dashboard', component: SettingsRouteStub },
          { path: 'business/clients', component: SettingsRouteStub },
        ]),
      ],
    }).compileComponents();

    await TestBed.inject(Router).navigateByUrl('/business/settings');
    fixture = TestBed.createComponent(SalonSettingsPageComponent);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('renders the salon profile and weekly opening hours', () => {
    const page = fixture.nativeElement as HTMLElement;

    expect(page.textContent).toContain('Ustawienia salonu');
    expect(page.textContent).toContain('Informacje podstawowe i zdjęcie');
    expect(page.querySelectorAll('.hours-row')).toHaveLength(7);
    expect(page.querySelectorAll('.hours-row .time-range')).toHaveLength(6);
    expect(page.querySelector('.closed-badge')?.textContent).toContain('Zamknięte');
    expect(page.querySelector('[aria-current="page"]')?.textContent).toContain('Ustawienia salonu');
  });

  it('validates and saves salon profile data', () => {
    component.salonName = '  ';
    component.saveProfile();
    expect(component.profileStatus).toContain('Uzupełnij');

    component.salonName = '  Barber Studio  ';
    component.saveProfile();
    expect(component.salonName).toBe('Barber Studio');
    expect(component.profileStatus).toBe('Dane salonu zapisane.');
  });

  it('toggles a weekday and saves valid opening hours', () => {
    const monday = component.openingDays[0];
    component.toggleDay(monday);
    expect(monday.enabled).toBe(false);
    component.toggleDay(monday);
    expect(monday.enabled).toBe(true);

    component.saveHours();
    expect(component.hoursStatus).toBe('Godziny otwarcia zostały zapisane.');
  });

  it('rejects invalid opening time ranges', () => {
    component.openingDays[0].opensAt = '19:00';
    component.openingDays[0].closesAt = '09:00';
    component.saveHours();

    expect(component.hoursStatus).toContain('Poniedziałek');
  });

  it('renders the shared admin sidebar', () => {
    expect(fixture.nativeElement.querySelector('app-admin-side-bar')).toBeTruthy();
  });
});
