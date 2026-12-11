import { Component } from '@angular/core';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter, Router } from '@angular/router';
import { ServicesPageComponent } from './services-page';

@Component({ template: '' })
class ServicesRouteStub {}

describe('ServicesPageComponent', () => {
  let fixture: ComponentFixture<ServicesPageComponent>;
  let component: ServicesPageComponent;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ServicesPageComponent],
      providers: [
        provideRouter([
          { path: 'business/services', component: ServicesRouteStub },
          { path: 'business/dashboard', component: ServicesRouteStub },
          { path: 'business/clients', component: ServicesRouteStub },
          { path: 'business/settings', component: ServicesRouteStub },
        ]),
      ],
    }).compileComponents();

    await TestBed.inject(Router).navigateByUrl('/business/services');
    fixture = TestBed.createComponent(ServicesPageComponent);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('opens the creation dialog without edit title', () => {
    fixture.nativeElement.querySelector('.page-heading .primary-button').click();
    fixture.detectChanges();

    expect(fixture.nativeElement.querySelector('[role="dialog"]')).toBeTruthy();
    expect(fixture.nativeElement.querySelector('#service-modal-title')?.textContent).toBe(
      'Dodaj usługę',
    );
    expect(fixture.nativeElement.querySelector('#service-modal-title')?.textContent).not.toContain(
      'Edytuj',
    );
  });

  it('opens the edit dialog prefilled and without create title', () => {
    fixture.nativeElement.querySelector('.edit-button').click();
    fixture.detectChanges();

    expect(fixture.nativeElement.querySelector('#service-modal-title')?.textContent).toBe(
      'Edytuj usługę',
    );
    expect(
      (fixture.nativeElement.querySelector('input[type="text"]') as HTMLInputElement).value,
    ).toBe('Strzyżenie męskie klasyczne');
  });

  it('creates a service from the dialog', () => {
    component.openCreateModal();
    component.draft = {
      name: 'Nowa usługa',
      description: 'Opis',
      price: '95',
      duration: '45',
    };
    component.saveService();

    expect(component.services).toHaveLength(4);
    expect(component.services[3]).toMatchObject({ name: 'Nowa usługa', price: 95, duration: 45 });
    expect(component.isModalOpen).toBe(false);
  });

  it('updates an existing service from the dialog', () => {
    component.openEditModal(component.services[0]);
    component.draft.name = 'Zmienione strzyżenie';
    component.saveService();

    expect(component.services[0].name).toBe('Zmienione strzyżenie');
    expect(component.services).toHaveLength(3);
    expect(component.isModalOpen).toBe(false);
  });

  it('keeps the dialog open when duration is invalid', () => {
    component.openCreateModal();
    component.draft = { name: 'Nowa usługa', description: '', price: '80', duration: '0' };
    component.saveService();

    expect(component.isModalOpen).toBe(true);
    expect(component.formError).toContain('dodatnią liczbą minut');
  });

  it('asks for confirmation before deleting a service', () => {
    const service = component.services[0];
    (fixture.nativeElement.querySelector('.delete-button') as HTMLButtonElement).click();
    fixture.detectChanges();

    expect(fixture.nativeElement.querySelector('[role="alertdialog"]')?.textContent).toContain(
      service.name,
    );
    expect(component.services).toHaveLength(3);

    fixture.nativeElement.querySelector('.confirm-delete-button').click();
    fixture.detectChanges();

    expect(component.services).toHaveLength(2);
    expect(component.services.some((item) => item.id === service.id)).toBe(false);
    expect(fixture.nativeElement.querySelector('[role="alertdialog"]')).toBeNull();
  });

  it('keeps a service when deletion is cancelled', () => {
    component.requestDelete(component.services[0]);
    component.cancelDelete();

    expect(component.services).toHaveLength(3);
    expect(component.pendingDeletion).toBeNull();
  });
});
