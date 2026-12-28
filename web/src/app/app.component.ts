import { Component, computed, inject, signal } from '@angular/core';
import {
  AbstractControl,
  FormBuilder,
  ReactiveFormsModule,
  ValidationErrors,
  Validators
} from '@angular/forms';
import { firstValueFrom } from 'rxjs';
import {
  ApplicationStatus,
  JobApplication,
  JobApplicationRequest
} from './models/job-application';
import { JobApplicationService } from './services/job-application.service';

function dateNotFuture(control: AbstractControl): ValidationErrors | null {
  if (!control.value) {
    return null;
  }

  const today = new Date();
  const localToday = [
    today.getFullYear(),
    String(today.getMonth() + 1).padStart(2, '0'),
    String(today.getDate()).padStart(2, '0')
  ].join('-');

  return control.value > localToday ? { futureDate: true } : null;
}

@Component({
  selector: 'app-root',
  imports: [ReactiveFormsModule],
  templateUrl: './app.component.html',
  styleUrl: './app.component.css'
})
export class AppComponent {
  private readonly service = inject(JobApplicationService);
  private readonly formBuilder = inject(FormBuilder);

  readonly statuses: ApplicationStatus[] = ['Applied', 'Interview', 'Offer', 'Rejected'];
  readonly applications = signal<JobApplication[]>([]);
  readonly loading = signal(false);
  readonly error = signal('');
  readonly editingId = signal<number | null>(null);
  readonly statusFilter = signal<ApplicationStatus | ''>('');
  readonly search = signal('');
  readonly visibleCount = computed(() => this.applications().length);

  readonly applicationForm = this.formBuilder.nonNullable.group({
    company: ['', [Validators.required, Validators.maxLength(100)]],
    role: ['', [Validators.required, Validators.maxLength(100)]],
    status: ['Applied' as ApplicationStatus, Validators.required],
    appliedDate: [
      new Date().toISOString().slice(0, 10),
      [Validators.required, dateNotFuture]
    ],
    notes: ['', Validators.maxLength(2000)]
  });

  constructor() {
    void this.loadApplications();
  }

  async loadApplications(): Promise<void> {
    this.loading.set(true);
    this.error.set('');

    try {
      const applications = await firstValueFrom(
        this.service.getAll(this.statusFilter(), this.search())
      );
      this.applications.set(applications);
    } catch {
      this.error.set('Could not load applications. Make sure the API is running.');
    } finally {
      this.loading.set(false);
    }
  }

  setStatusFilter(status: string): void {
    this.statusFilter.set(status as ApplicationStatus | '');
    void this.loadApplications();
  }

  setSearch(value: string): void {
    this.search.set(value);
  }

  edit(application: JobApplication): void {
    this.editingId.set(application.id);
    this.applicationForm.reset({
      company: application.company,
      role: application.role,
      status: application.status,
      appliedDate: application.appliedDate,
      notes: application.notes ?? ''
    });
  }

  cancelEdit(): void {
    this.editingId.set(null);
    this.applicationForm.reset({
      company: '',
      role: '',
      status: 'Applied',
      appliedDate: new Date().toISOString().slice(0, 10),
      notes: ''
    });
  }

  async save(): Promise<void> {
    if (this.applicationForm.invalid) {
      this.applicationForm.markAllAsTouched();
      return;
    }

    const formValue = this.applicationForm.getRawValue();
    const request: JobApplicationRequest = {
      company: formValue.company.trim(),
      role: formValue.role.trim(),
      status: formValue.status,
      appliedDate: formValue.appliedDate,
      notes: formValue.notes.trim() || null
    };

    this.loading.set(true);
    this.error.set('');

    try {
      const id = this.editingId();
      if (id === null) {
        await firstValueFrom(this.service.create(request));
      } else {
        await firstValueFrom(this.service.update(id, request));
      }

      this.cancelEdit();
      await this.loadApplications();
    } catch {
      this.error.set('Could not save the application. Check the form and try again.');
      this.loading.set(false);
    }
  }

  async remove(application: JobApplication): Promise<void> {
    if (!window.confirm(`Delete the application to ${application.company}?`)) {
      return;
    }

    this.loading.set(true);
    this.error.set('');

    try {
      await firstValueFrom(this.service.delete(application.id));
      await this.loadApplications();
    } catch {
      this.error.set('Could not delete the application.');
      this.loading.set(false);
    }
  }
}
