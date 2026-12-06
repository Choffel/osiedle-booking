import { Component, HostListener } from '@angular/core';
import { AdminSideBar } from '../../Components/admin-side-bar/admin-side-bar';
import { FooterComponent } from '../../../../shared/components/footer/footer';
import { HeaderComponent } from '../../../../shared/components/header/header';

interface SalonService {
  id: number;
  name: string;
  description: string;
  price: number;
  duration: number;
}

interface ServiceDraft {
  name: string;
  description: string;
  price: string;
  duration: string;
}

@Component({
  imports: [AdminSideBar, HeaderComponent, FooterComponent],
  selector: 'app-services-page',
  styleUrl: './services-page.scss',
  templateUrl: './services-page.html',
})
export class ServicesPageComponent {
  readonly services: SalonService[] = [
    {
      id: 1,
      name: 'Strzyżenie męskie klasyczne',
      description: 'Klasyczne strzyżenie dopasowane do kształtu twarzy.',
      price: 80,
      duration: 45,
    },
    {
      id: 2,
      name: 'Strzyżenie + Broda',
      description: 'Strzyżenie włosów i modelowanie brody.',
      price: 120,
      duration: 60,
    },
    {
      id: 3,
      name: 'Trymowanie brody',
      description: 'Konturowanie i pielęgnacja brody.',
      price: 50,
      duration: 30,
    },
  ];

  isModalOpen = false;
  editingServiceId: number | null = null;
  draft: ServiceDraft = this.emptyDraft();
  formError = '';
  private nextServiceId = 4;
  private servicePendingDeletion: SalonService | null = null;
  deleteStatus = '';

  get pendingDeletion(): SalonService | null {
    return this.servicePendingDeletion;
  }

  get isEditing(): boolean {
    return this.editingServiceId !== null;
  }

  openCreateModal(): void {
    this.editingServiceId = null;
    this.draft = this.emptyDraft();
    this.formError = '';
    this.isModalOpen = true;
  }

  openEditModal(service: SalonService): void {
    this.editingServiceId = service.id;
    this.draft = {
      name: service.name,
      description: service.description,
      price: String(service.price),
      duration: String(service.duration),
    };
    this.formError = '';
    this.isModalOpen = true;
  }

  closeModal(): void {
    this.isModalOpen = false;
    this.formError = '';
  }

  updateDraft(field: keyof ServiceDraft, event: Event): void {
    const target = event.target;
    if (target instanceof HTMLInputElement || target instanceof HTMLTextAreaElement) {
      this.draft[field] = target.value;
      this.formError = '';
    }
  }

  saveService(): void {
    const name = this.draft.name.trim();
    const price = Number(this.draft.price);
    const duration = Number(this.draft.duration);

    if (!name || !this.draft.duration.trim()) {
      this.formError = 'Uzupełnij nazwę usługi i czas trwania.';
      return;
    }
    if (!Number.isFinite(price) || price < 0) {
      this.formError = 'Cena musi być liczbą równą lub większą od zera.';
      return;
    }
    if (!Number.isInteger(duration) || duration <= 0) {
      this.formError = 'Czas trwania musi być dodatnią liczbą minut.';
      return;
    }

    const service: SalonService = {
      id: this.editingServiceId ?? this.nextServiceId++,
      name,
      description: this.draft.description.trim(),
      price,
      duration,
    };

    if (this.editingServiceId === null) {
      this.services.push(service);
    } else {
      const index = this.services.findIndex((item) => item.id === this.editingServiceId);
      if (index < 0) {
        this.formError = 'Nie udało się znaleźć edytowanej usługi.';
        return;
      }
      this.services[index] = service;
    }

    this.closeModal();
  }

  requestDelete(service: SalonService): void {
    this.servicePendingDeletion = service;
    this.deleteStatus = '';
  }

  cancelDelete(): void {
    this.servicePendingDeletion = null;
  }

  confirmDelete(): void {
    const serviceToDelete = this.servicePendingDeletion;
    if (!serviceToDelete) {
      return;
    }

    const index = this.services.findIndex((service) => service.id === serviceToDelete.id);
    if (index < 0) {
      this.servicePendingDeletion = null;
      this.deleteStatus = 'Nie udało się znaleźć usługi do usunięcia.';
      return;
    }

    this.services.splice(index, 1);
    this.servicePendingDeletion = null;
    this.deleteStatus = `Usługa „${serviceToDelete.name}” została usunięta.`;
  }

  @HostListener('document:keydown.escape')
  closeOnEscape(): void {
    if (this.isModalOpen) {
      this.closeModal();
    } else if (this.pendingDeletion) {
      this.cancelDelete();
    }
  }

  private emptyDraft(): ServiceDraft {
    return { name: '', description: '', price: '80', duration: '' };
  }
}
