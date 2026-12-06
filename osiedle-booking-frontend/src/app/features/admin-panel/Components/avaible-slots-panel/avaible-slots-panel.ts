import { Component } from '@angular/core';

type AppointmentTone = 'rose' | 'sand' | 'mint';

interface Appointment {
  time: string;
  customer: string;
  service: string;
  duration: number;
  tone: AppointmentTone;
}

interface CalendarDay {
  date: Date;
  key: string;
  dayNumber: number;
  shortWeekday: string;
}

@Component({
  imports: [],
  selector: 'app-avaible-slots-panel',
  styleUrl: './avaible-slots-panel.scss',
  templateUrl: './avaible-slots-panel.html',
})
export class AvaibleSlotsPanel {
  private readonly today = this.startOfDay(new Date());
  private weekStart = this.startOfWeek(this.today);
  selectedDate = new Date(this.weekStart);
  readonly hours = Array.from({ length: 10 }, (_, index) => index + 9);

  private readonly demoAppointments: Appointment[] = [
    { time: '09:00', customer: 'Kamil W.', service: 'Strzyżenie męskie', duration: 90, tone: 'rose' },
    { time: '10:30', customer: 'Piotr N.', service: 'Broda i wąsy', duration: 60, tone: 'sand' },
    { time: '11:30', customer: 'Marek K.', service: 'Combo Master', duration: 90, tone: 'mint' },
    { time: '13:00', customer: 'Artur J.', service: 'Trymowanie brody', duration: 60, tone: 'sand' },
    { time: '14:00', customer: 'Tomasz Z.', service: 'Strzyżenie klasyczne', duration: 60, tone: 'rose' },
    { time: '15:00', customer: 'Dawid M.', service: 'Strzyżenie + Broda', duration: 60, tone: 'mint' },
    { time: '16:00', customer: 'Michał S.', service: 'Strzyżenie męskie', duration: 90, tone: 'mint' },
  ];

  get weekDays(): CalendarDay[] {
    const weekdayLabels = ['Pn', 'Wt', 'Śr', 'Cz', 'Pt', 'Sb'];

    return weekdayLabels.map((shortWeekday, index) => {
      const date = this.addDays(this.weekStart, index);
      return {
        date,
        key: this.dateKey(date),
        dayNumber: date.getDate(),
        shortWeekday,
      };
    });
  }

  get weekDateLabel(): string {
    const label = this.selectedDate.toLocaleDateString('pl-PL', {
      weekday: 'long',
      day: 'numeric',
      month: 'long',
    });
    return `${label.charAt(0).toUpperCase()}${label.slice(1)}`;
  }

  get selectedDayKey(): string {
    return this.dateKey(this.selectedDate);
  }

  get appointments(): Appointment[] {
    return this.demoAppointments;
  }

  showToday(): void {
    this.weekStart = this.startOfWeek(this.today);
    const dayOfWeek = (this.today.getDay() + 6) % 7;
    this.selectedDate = this.addDays(this.weekStart, Math.min(dayOfWeek, 5));
  }

  changeWeek(offset: number): void {
    this.weekStart = this.addDays(this.weekStart, offset * 7);
    this.selectedDate = new Date(this.weekStart);
  }

  selectDay(day: CalendarDay): void {
    this.selectedDate = new Date(day.date);
  }

  appointmentTop(appointment: Appointment): number {
    const [hours, minutes] = appointment.time.split(':').map(Number);
    return (hours - 9) * 64 + (minutes / 60) * 64;
  }

  private startOfWeek(date: Date): Date {
    const monday = this.startOfDay(date);
    monday.setDate(monday.getDate() - ((monday.getDay() + 6) % 7));
    return monday;
  }

  private addDays(date: Date, count: number): Date {
    const result = new Date(date);
    result.setDate(result.getDate() + count);
    return result;
  }

  private dateKey(date: Date): string {
    const year = date.getFullYear();
    const month = String(date.getMonth() + 1).padStart(2, '0');
    const day = String(date.getDate()).padStart(2, '0');
    return `${year}-${month}-${day}`;
  }

  private startOfDay(date: Date): Date {
    return new Date(date.getFullYear(), date.getMonth(), date.getDate());
  }
}
