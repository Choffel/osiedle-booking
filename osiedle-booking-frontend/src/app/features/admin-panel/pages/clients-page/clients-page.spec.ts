import { ComponentFixture, TestBed } from '@angular/core/testing';
import { Component } from '@angular/core';
import { provideRouter, Router } from '@angular/router';
import { ClientsPageComponent } from './clients-page';

@Component({ template: '' })
class ClientsRouteStub {}

describe('ClientsPageComponent', () => {
  let fixture: ComponentFixture<ClientsPageComponent>;
  let component: ClientsPageComponent;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ClientsPageComponent],
      providers: [
        provideRouter([
          { path: 'business/dashboard', component: ClientsRouteStub },
          { path: 'business/clients', component: ClientsRouteStub },
        ]),
      ],
    }).compileComponents();

    await TestBed.inject(Router).navigateByUrl('/business/clients');
    fixture = TestBed.createComponent(ClientsPageComponent);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('renders the client list and selected client details', () => {
    const page = fixture.nativeElement as HTMLElement;

    expect(page.textContent).toContain('Klienci — Karta po wizycie');
    expect(page.querySelectorAll('.client-item')).toHaveLength(4);
    expect(page.querySelector('.client-item[aria-pressed="true"]')?.textContent).toContain(
      'Kamil Wójcik',
    );
    expect(page.querySelector('.client-profile')?.textContent).toContain('+48 602 419 820');
    expect(page.querySelector('app-header')).toBeTruthy();
    expect(page.querySelector('app-footer')).toBeTruthy();
    expect(page.querySelector('app-admin-side-bar')).toBeTruthy();
    expect(page.querySelector('[aria-current="page"]')?.textContent).toContain('Klienci');
  });

  it('updates client details when selecting another client', () => {
    const secondClient = fixture.nativeElement.querySelectorAll(
      '.client-item',
    )[1] as HTMLButtonElement;
    secondClient.click();
    fixture.detectChanges();

    expect(component.selectedClient.name).toBe('Piotr Nowak');
    expect(fixture.nativeElement.querySelector('.client-profile h2')?.textContent).toContain(
      'Piotr Nowak',
    );
    expect(
      fixture.nativeElement.querySelector('.client-item[aria-pressed="true"]')?.textContent,
    ).toContain('Piotr Nowak');
  });

  it('saves a client note to the note history', () => {
    const textarea = fixture.nativeElement.querySelector('#client-note') as HTMLTextAreaElement;
    textarea.value = 'Prośba o krótsze boki podczas kolejnej wizyty.';
    textarea.dispatchEvent(new Event('input', { bubbles: true }));
    (fixture.nativeElement.querySelector('.primary-button') as HTMLButtonElement).click();
    fixture.detectChanges();

    expect(component.selectedClient.notes[0].text).toBe(component.draftNote);
    expect(fixture.nativeElement.querySelector('.note-history')?.textContent).toContain(
      'Prośba o krótsze boki podczas kolejnej wizyty.',
    );
    expect(component.noteStatus).toBe('Zapisano pomyślnie');
  });

  it('requires a note before saving', () => {
    component.draftNote = '   ';
    component.saveNote();

    expect(component.noteStatus).toBe('Wpisz notatkę przed zapisaniem.');
    expect(component.selectedClient.notes).toHaveLength(2);
  });
});
