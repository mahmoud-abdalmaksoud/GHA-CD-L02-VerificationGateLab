import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { HttpClient } from '@angular/common/http';

interface RuntimeConfig {
  environmentName: string;
  apiBaseUrl: string;
}

interface EventItem {
  id: string;
  title: string;
  venue: string;
  startsAtUtc: string;
  priceUsd: number;
  availableSeats: number;
}

interface ReservationReceipt {
  confirmationCode: string;
  eventTitle: string;
  customerName: string;
  quantity: number;
  totalUsd: number;
}

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [CommonModule, FormsModule],
  template: `
    <div class="shell">
      <header class="topbar">
        <div>
          <h1>TicketFlow</h1>
          <p class="subtitle">Lesson 02 — Post-Deployment Verification Gate Lab</p>
        </div>
        <span class="badge" data-testid="env-badge">{{ config.environmentName }}</span>
      </header>

      <main class="grid">
        <section class="panel">
          <h2>Upcoming Events</h2>
          <p *ngIf="loadError" class="error" data-testid="load-error">{{ loadError }}</p>
          <div class="card-list">
            <article class="card" *ngFor="let ev of events" data-testid="event-card">
              <h3 data-testid="event-title">{{ ev.title }}</h3>
              <p>{{ ev.venue }} &middot; \${{ ev.priceUsd }} &middot; {{ ev.availableSeats }} seats left</p>
              <button type="button" data-testid="select-event-btn" (click)="selectEvent(ev)">
                Select Event
              </button>
            </article>
          </div>
        </section>

        <section class="panel">
          <h2>Reservation Desk</h2>
          <div *ngIf="!selectedEvent" class="muted">
            Choose an event on the left to inspect details and reserve tickets.
          </div>

          <div *ngIf="selectedEvent">
            <h3 data-testid="selected-event-title">{{ selectedEvent.title }}</h3>
            <p class="muted">{{ selectedEvent.venue }} — \${{ selectedEvent.priceUsd }} per ticket</p>

            <form (ngSubmit)="submitReservation()" class="form">
              <label>
                Customer Name
                <input name="customerName" [(ngModel)]="customerName" data-testid="customer-name-input" required />
              </label>
              <label>
                Quantity
                <input name="quantity" type="number" min="1" max="10" [(ngModel)]="quantity" data-testid="quantity-input" required />
              </label>
              <button type="submit" data-testid="reserve-btn">Reserve Tickets</button>
            </form>

            <p *ngIf="bookingError" class="error" data-testid="booking-error">{{ bookingError }}</p>
            <div *ngIf="receipt" class="success" data-testid="booking-confirmation">
              <strong>Confirmed: {{ receipt.confirmationCode }}</strong>
              <div>{{ receipt.customerName }} reserved {{ receipt.quantity }}x {{ receipt.eventTitle }} (\${{ receipt.totalUsd }})</div>
            </div>
          </div>
        </section>
      </main>
    </div>
  `
})
export class AppComponent implements OnInit {
  private readonly http = inject(HttpClient);

  config: RuntimeConfig = { environmentName: 'LOADING', apiBaseUrl: '/api' };
  events: EventItem[] = [];
  selectedEvent: EventItem | null = null;
  customerName = '';
  quantity = 1;
  loadError = '';
  bookingError = '';
  receipt: ReservationReceipt | null = null;

  ngOnInit(): void {
    this.http.get<RuntimeConfig>('/assets/config.json').subscribe({
      next: (cfg) => {
        this.config = cfg;
        this.loadEvents();
      },
      error: () => {
        this.config = { environmentName: 'DEFAULT', apiBaseUrl: '/api' };
        this.loadEvents();
      }
    });
  }

  loadEvents(): void {
    this.http.get<EventItem[]>(`${this.config.apiBaseUrl}/events`).subscribe({
      next: (items) => {
        this.events = items;
        this.loadError = '';
      },
      error: () => {
        this.loadError = 'Failed to load catalog events from API.';
      }
    });
  }

  selectEvent(ev: EventItem): void {
    this.selectedEvent = ev;
    this.receipt = null;
    this.bookingError = '';
  }

  submitReservation(): void {
    if (!this.selectedEvent) return;
    this.http
      .post<ReservationReceipt>(`${this.config.apiBaseUrl}/reservations`, {
        eventId: this.selectedEvent.id,
        customerName: this.customerName,
        quantity: Number(this.quantity)
      })
      .subscribe({
        next: (res) => {
          this.receipt = res;
          this.bookingError = '';
          this.loadEvents();
        },
        error: (err) => {
          this.bookingError = err?.error?.error ?? 'Reservation request failed.';
        }
      });
  }
}
