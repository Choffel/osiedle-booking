import { Component, OnDestroy } from '@angular/core';
import { AdminSideBar } from '../../Components/admin-side-bar/admin-side-bar';

interface OpeningDay {
  name: string;
  enabled: boolean;
  opensAt: string;
  closesAt: string;
}

@Component({
  imports: [AdminSideBar],
  selector: 'app-salon-settings-page',
  styleUrl: './salon-settings-page.scss',
  templateUrl: './salon-settings-page.html',
})
export class SalonSettingsPageComponent implements OnDestroy {
  salonName = 'Kosa & Brzytwa Barber Studio';
  description =
    'Nowoczesny salon barberski w centrum miasta. Specjalizujemy się w precyzyjnym strzyżeniu męskim, pielęgnacji brody oraz tradycyjnym goleniu brzytwą.';
  city = 'Warszawa';
  address = 'ul. Mokotowska 49';
  salonPhoto: string | null = null;
  profileStatus = '';
  hoursStatus = '';

  readonly openingDays: OpeningDay[] = [
    { name: 'Poniedziałek', enabled: true, opensAt: '09:00', closesAt: '19:00' },
    { name: 'Wtorek', enabled: true, opensAt: '09:00', closesAt: '19:00' },
    { name: 'Środa', enabled: true, opensAt: '09:00', closesAt: '19:00' },
    { name: 'Czwartek', enabled: true, opensAt: '09:00', closesAt: '19:00' },
    { name: 'Piątek', enabled: true, opensAt: '09:00', closesAt: '19:00' },
    { name: 'Sobota', enabled: true, opensAt: '09:00', closesAt: '15:00' },
    { name: 'Niedziela', enabled: false, opensAt: '09:00', closesAt: '17:00' },
  ];

  private readonly timeOptions = this.createTimeOptions();

  get openingTimeOptions(): readonly string[] {
    return this.timeOptions;
  }

  formatTime(time: string): string {
    const [hour, minute] = time.split(':').map(Number);
    const period = hour < 12 ? 'AM' : 'PM';
    const displayHour = hour % 12 || 12;
    return `${String(displayHour).padStart(2, '0')}:${String(minute).padStart(2, '0')} ${period}`;
  }

  updateTextField(field: 'salonName' | 'description' | 'address', event: Event): void {
    const target = event.target;
    if (!(target instanceof HTMLInputElement || target instanceof HTMLTextAreaElement)) {
      return;
    }

    this[field] = target.value;
    this.profileStatus = '';
  }

  updateCity(event: Event): void {
    const target = event.target;
    if (target instanceof HTMLSelectElement) {
      this.city = target.value;
      this.profileStatus = '';
    }
  }

  saveProfile(): void {
    if (!this.salonName.trim() || !this.city.trim() || !this.address.trim()) {
      this.profileStatus = 'Uzupełnij nazwę salonu, miasto i adres.';
      return;
    }

    this.salonName = this.salonName.trim();
    this.address = this.address.trim();
    this.profileStatus = 'Dane salonu zapisane.';
  }

  handlePhotoUpload(event: Event): void {
    const target = event.target;
    if (!(target instanceof HTMLInputElement)) {
      return;
    }

    const file = target.files?.[0];
    if (!file) {
      return;
    }
    if (!['image/jpeg', 'image/png'].includes(file.type)) {
      this.profileStatus = 'Wybierz zdjęcie w formacie JPG lub PNG.';
      target.value = '';
      return;
    }

    const previousPhoto = this.salonPhoto;
    if (previousPhoto) {
      URL.revokeObjectURL(previousPhoto);
    }

    this.salonPhoto = URL.createObjectURL(file);
    this.profileStatus = 'Zdjęcie salonu zostało zaktualizowane.';
    target.value = '';
  }

  toggleDay(day: OpeningDay): void {
    day.enabled = !day.enabled;
    this.hoursStatus = '';
  }

  updateOpeningTime(day: OpeningDay, field: 'opensAt' | 'closesAt', event: Event): void {
    const target = event.target;
    if (target instanceof HTMLSelectElement && this.timeOptions.includes(target.value)) {
      day[field] = target.value;
      this.hoursStatus = '';
    }
  }

  saveHours(): void {
    const invalidDay = this.openingDays.find((day) => day.enabled && day.opensAt >= day.closesAt);
    if (invalidDay) {
      this.hoursStatus = `Godzina zamknięcia musi być późniejsza niż otwarcia: ${invalidDay.name}.`;
      return;
    }

    this.hoursStatus = 'Godziny otwarcia zostały zapisane.';
  }

  ngOnDestroy(): void {
    if (this.salonPhoto) {
      URL.revokeObjectURL(this.salonPhoto);
    }
  }

  private createTimeOptions(): string[] {
    return Array.from({ length: 48 }, (_, index) => {
      const hours = String(Math.floor(index / 2)).padStart(2, '0');
      const minutes = index % 2 === 0 ? '00' : '30';
      return `${hours}:${minutes}`;
    });
  }
}
