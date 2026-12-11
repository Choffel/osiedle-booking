import { Component } from '@angular/core';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter, Router } from '@angular/router';
import { AdminSideBar } from './admin-side-bar';

@Component({ template: '' })
class AdminRouteStub {}

describe('AdminSideBar', () => {
  let component: AdminSideBar;
  let fixture: ComponentFixture<AdminSideBar>;
  let router: Router;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AdminSideBar],
      providers: [
        provideRouter([
          { path: 'business/dashboard', component: AdminRouteStub },
          { path: 'business/clients', component: AdminRouteStub },
        ]),
      ],
    }).compileComponents();

    router = TestBed.inject(Router);
    await router.navigateByUrl('/business/dashboard');
    fixture = TestBed.createComponent(AdminSideBar);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('should render the admin navigation with the calendar selected', () => {
    const sidebar = fixture.nativeElement as HTMLElement;

    expect(sidebar.textContent).toContain('Barberio');
    expect(sidebar.textContent).toContain('Kalendarz i wizyty');
    expect(sidebar.querySelector('[aria-current="page"]')?.textContent).toContain(
      'Kalendarz i wizyty',
    );
    expect(sidebar.textContent).toContain('Klienci');
    expect(sidebar.querySelectorAll('.navigation-link')).toHaveLength(4);
  });

  it('marks the clients tab active when navigating to the clients page', async () => {
    await router.navigateByUrl('/business/clients');
    fixture.detectChanges();

    const sidebar = fixture.nativeElement as HTMLElement;
    expect(sidebar.querySelector('[aria-current="page"]')?.textContent).toContain('Klienci');
  });
});
