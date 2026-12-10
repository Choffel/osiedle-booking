import { Component, OnDestroy } from '@angular/core';
import { AdminSideBar } from '../../Components/admin-side-bar/admin-side-bar';
import { FooterComponent } from '../../../../shared/components/footer/footer';
import { HeaderComponent } from '../../../../shared/components/header/header';

interface ClientNote {
  date: string;
  service: string;
  text: string;
}

interface Client {
  id: number;
  name: string;
  service: string;
  time: string;
  lastVisit: string;
  phone: string;
  rating: number;
  note: string;
  notes: ClientNote[];
}

type PhotoKind = 'before' | 'after';

@Component({
  imports: [AdminSideBar, HeaderComponent, FooterComponent],
  selector: 'app-clients-page',
  styleUrl: './clients-page.scss',
  templateUrl: './clients-page.html',
})
export class ClientsPageComponent implements OnDestroy {
  readonly clients: Client[] = [
    {
      id: 1,
      name: 'Kamil Wójcik',
      service: 'Strzyżenie + Broda',
      time: '09:30',
      lastVisit: '24 paź',
      phone: '+48 602 419 820',
      rating: 4,
      note: 'Włosy gęste, boki cieniowane od zera (skin fade), góra skrócona o 2 cm. Na brodę olejek drzewny.',
      notes: [
        {
          date: '12 paź',
          service: 'Strzyżenie klasyczne',
          text: 'Klient preferuje boki na 3mm, góra nożyczkami.',
        },
        {
          date: '28 wrz',
          service: 'Strzyżenie + Broda',
          text: 'Wrażliwa skóra szyi, użyć łagodnego balsamu.',
        },
      ],
    },
    {
      id: 2,
      name: 'Piotr Nowak',
      service: 'Strzyżenie klasyczne',
      time: '11:00',
      lastVisit: '24 paź',
      phone: '+48 602 419 821',
      rating: 0,
      note: '',
      notes: [],
    },
    {
      id: 3,
      name: 'Marek Kowalski',
      service: 'Trymowanie brody',
      time: '12:15',
      lastVisit: '24 paź',
      phone: '+48 602 419 822',
      rating: 0,
      note: '',
      notes: [],
    },
    {
      id: 4,
      name: 'Tomasz Zieliński',
      service: 'Strzyżenie maszynką',
      time: 'Wczoraj',
      lastVisit: '23 paź',
      phone: '+48 602 419 823',
      rating: 0,
      note: '',
      notes: [],
    },
  ];

  selectedClient = this.clients[0];
  draftNote = this.selectedClient.note;
  selectedRating = this.selectedClient.rating;
  noteStatus = '';
  photoStatus = '';
  readonly photoPreviews: Record<PhotoKind, string | null> = { before: null, after: null };
  private readonly photoPreviewsByClient = new Map<number, Record<PhotoKind, string | null>>();
  private readonly photoUrls = new Set<string>();

  selectClient(client: Client): void {
    this.selectedClient = client;
    this.draftNote = client.note;
    this.selectedRating = client.rating;
    this.noteStatus = '';
    this.photoStatus = '';
    this.photoPreviews.before = this.photoPreviewsByClient.get(client.id)?.before ?? null;
    this.photoPreviews.after = this.photoPreviewsByClient.get(client.id)?.after ?? null;
  }

  updateDraft(event: Event): void {
    const target = event.target;
    if (target instanceof HTMLTextAreaElement) {
      this.draftNote = target.value;
      this.noteStatus = '';
    }
  }

  setRating(rating: number): void {
    this.selectedRating = rating;
    this.selectedClient.rating = rating;
  }

  saveNote(): void {
    const note = this.draftNote.trim();
    if (!note) {
      this.noteStatus = 'Wpisz notatkę przed zapisaniem.';
      return;
    }

    const updatedClient: Client = {
      ...this.selectedClient,
      note,
      notes: [
        {
          date: 'Dzisiaj',
          service: this.selectedClient.service,
          text: note,
        },
        ...this.selectedClient.notes,
      ],
    };
    const selectedIndex = this.clients.findIndex((client) => client.id === updatedClient.id);
    this.clients[selectedIndex] = updatedClient;
    this.selectedClient = updatedClient;
    this.noteStatus = 'Zapisano pomyślnie';
  }

  handlePhotoUpload(kind: PhotoKind, event: Event): void {
    const input = event.target;
    if (!(input instanceof HTMLInputElement)) {
      return;
    }

    const file = input.files?.[0];
    if (!file) {
      return;
    }
    if (!file.type.startsWith('image/')) {
      this.photoStatus = 'Wybierz plik graficzny.';
      input.value = '';
      return;
    }

    const previousUrl = this.photoPreviews[kind];
    if (previousUrl) {
      URL.revokeObjectURL(previousUrl);
      this.photoUrls.delete(previousUrl);
    }

    const previewUrl = URL.createObjectURL(file);
    this.photoUrls.add(previewUrl);
    this.photoPreviews[kind] = previewUrl;
    this.photoPreviewsByClient.set(this.selectedClient.id, { ...this.photoPreviews });
    this.photoStatus = `Zdjęcie „${kind === 'before' ? 'Przed' : 'Po'}” dodane.`;
    input.value = '';
  }

  savePhotos(): void {
    if (!this.photoPreviews.before && !this.photoPreviews.after) {
      this.photoStatus = 'Dodaj zdjęcie przed lub po metamorfozie.';
      return;
    }
    this.photoStatus = 'Metamorfoza zapisana';
  }

  ngOnDestroy(): void {
    for (const url of this.photoUrls) {
      URL.revokeObjectURL(url);
    }
  }
}
