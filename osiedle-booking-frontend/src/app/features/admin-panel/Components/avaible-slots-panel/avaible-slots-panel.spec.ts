import { ComponentFixture, TestBed } from '@angular/core/testing';
import { AvaibleSlotsPanel } from './avaible-slots-panel';

describe('AvaibleSlotsPanel', () => {
  let component: AvaibleSlotsPanel;
  let fixture: ComponentFixture<AvaibleSlotsPanel>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AvaibleSlotsPanel],
    }).compileComponents();

    fixture = TestBed.createComponent(AvaibleSlotsPanel);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should render a weekly schedule with the selected day appointments', () => {
    const panel = fixture.nativeElement as HTMLElement;

    expect(panel.querySelectorAll('.day-tab')).toHaveLength(6);
    expect(panel.querySelector('.day-tab[aria-pressed="true"]')?.textContent).toContain('Pn');
    expect(panel.querySelectorAll('.hour-label')).toHaveLength(10);
    expect(panel.textContent).toContain('9:00');
    expect(panel.textContent).toContain('18:00');
    expect(panel.textContent).toContain('Kamil W.');
  });

  it('should change the selected date and week using the controls', () => {
    const previousLabel = component.weekDateLabel;
    const tuesdayTab = fixture.nativeElement.querySelectorAll('.day-tab')[1] as HTMLButtonElement;
    tuesdayTab.click();
    fixture.detectChanges();

    expect(component.weekDateLabel).not.toBe(previousLabel);
    expect(fixture.nativeElement.querySelector('.day-tab[aria-pressed="true"]')?.textContent).toContain('Wt');

    const nextWeekButton = fixture.nativeElement.querySelector(
      '[aria-label="Następny tydzień"]',
    ) as HTMLButtonElement;
    nextWeekButton.click();
    fixture.detectChanges();

    expect(component.weekDateLabel).not.toBe(previousLabel);
    expect(fixture.nativeElement.querySelector('.day-tab[aria-pressed="true"]')?.textContent).toContain('Pn');
  });

  it('should return to the current week with the today button', () => {
    component.changeWeek(1);
    fixture.detectChanges();

    fixture.nativeElement.querySelector('.today-button').click();
    fixture.detectChanges();

    const expectedDate = new Date();
    expectedDate.setHours(0, 0, 0, 0);
    if (expectedDate.getDay() === 0) {
      expectedDate.setDate(expectedDate.getDate() - 1);
    }

    expect(component.selectedDate.toDateString()).toBe(expectedDate.toDateString());
  });
});
