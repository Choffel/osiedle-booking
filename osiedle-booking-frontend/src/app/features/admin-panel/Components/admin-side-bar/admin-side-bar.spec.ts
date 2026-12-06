import { ComponentFixture, TestBed } from '@angular/core/testing';
import { AdminSideBar } from './admin-side-bar';

describe('AdminSideBar', () => {
  let component: AdminSideBar;
  let fixture: ComponentFixture<AdminSideBar>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AdminSideBar],
    }).compileComponents();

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
});
