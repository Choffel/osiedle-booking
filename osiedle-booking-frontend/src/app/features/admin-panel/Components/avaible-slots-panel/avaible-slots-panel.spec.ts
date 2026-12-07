import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting } from '@angular/common/http/testing';
import { ActivatedRoute, convertToParamMap } from '@angular/router';
import { HttpErrorResponse } from '@angular/common/http';
import { of, throwError } from 'rxjs';
import { vi } from 'vitest';
import { BookingsService } from '../../../../core/services/bookings.service';
import { BusinessesService } from '../../../../core/services/businesses.service';
import { AvaibleSlotsPanel } from './avaible-slots-panel';

describe('AvaibleSlotsPanel', () => {
  let component: AvaibleSlotsPanel;
  let fixture: ComponentFixture<AvaibleSlotsPanel>;
  const getAvailableSlots = vi.fn((_employeeId: string, _serviceId: string, _date: string) =>
    of([{ start: '2026-12-06T09:00:00', end: '2026-12-06T10:00:00' }]),
  );
  const businessesServiceStub = {
    getPublicEmployees: vi.fn(() =>
      throwError(
        () =>
          new HttpErrorResponse({
            status: 404,
            error: { code: 'Employee.NotFound', detail: 'Employee was not found' },
          }),
      ),
    ),
    getBusinessServices: vi.fn(() =>
      of([
        {
          bookableServiceId: 'service-1',
          employeeId: 'employee-1',
          serviceName: 'Manicure hybrydowy',
          price: 120,
          duration: '01:00:00',
        },
      ]),
    ),
  };
  const bookingsServiceStub = {
    getAvailableSlots,
  };

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AvaibleSlotsPanel],
      providers: [
        provideHttpClient(),
        provideHttpClientTesting(),
        {
          provide: ActivatedRoute,
          useValue: { queryParamMap: of(convertToParamMap({})) },
        },
        { provide: BusinessesService, useValue: businessesServiceStub },
        { provide: BookingsService, useValue: bookingsServiceStub },
      ],
    }).compileComponents();

    fixture = TestBed.createComponent(AvaibleSlotsPanel);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should render weekly availability from the API', () => {
    const panel = fixture.nativeElement as HTMLElement;

    expect(panel.querySelectorAll('.day-tab')).toHaveLength(7);
    expect(panel.querySelector('.day-tab[aria-pressed="true"]')).not.toBeNull();
    expect(panel.querySelectorAll('.hour-label')).toHaveLength(10);
    expect(panel.textContent).toContain('9:00');
    expect(panel.textContent).toContain('18:00');
    expect(panel.textContent).toContain('Wolny termin');
    expect(panel.textContent).toContain('Manicure hybrydowy');
    expect(panel.textContent).toContain('Właściciel salonu');
    expect(component.errorMessage).toBe('');
    expect(businessesServiceStub.getPublicEmployees).toHaveBeenCalledWith(
      '20000000-0000-0000-0000-000000000003',
    );
    expect(businessesServiceStub.getBusinessServices).toHaveBeenCalledWith(
      '20000000-0000-0000-0000-000000000003',
    );
  });

  it('should change the selected date and week using the controls', () => {
    const previousLabel = component.weekDateLabel;
    const tuesdayTab = fixture.nativeElement.querySelectorAll('.day-tab')[1] as HTMLButtonElement;
    tuesdayTab.click();
    fixture.detectChanges();

    expect(component.weekDateLabel).not.toBe(previousLabel);
    expect(
      fixture.nativeElement.querySelector('.day-tab[aria-pressed="true"]')?.textContent,
    ).toContain('Wt');
    expect(getAvailableSlots).toHaveBeenLastCalledWith(
      'employee-1',
      'service-1',
      component.selectedDayKey,
    );

    const nextWeekButton = fixture.nativeElement.querySelector(
      '[aria-label="Następny tydzień"]',
    ) as HTMLButtonElement;
    nextWeekButton.click();
    fixture.detectChanges();

    expect(component.weekDateLabel).not.toBe(previousLabel);
    expect(
      fixture.nativeElement.querySelector('.day-tab[aria-pressed="true"]')?.textContent,
    ).toContain('Pn');
  });

  it('should return to the current week with the today button', () => {
    component.changeWeek(1);
    fixture.detectChanges();

    fixture.nativeElement.querySelector('.today-button').click();
    fixture.detectChanges();

    const expectedDate = new Date();
    expectedDate.setHours(0, 0, 0, 0);
    expect(component.selectedDate.toDateString()).toBe(expectedDate.toDateString());
  });
});
