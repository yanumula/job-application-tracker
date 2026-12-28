import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting } from '@angular/common/http/testing';
import { of } from 'rxjs';
import { AppComponent } from './app.component';
import { JobApplicationService } from './services/job-application.service';

describe('AppComponent form', () => {
  beforeEach(async () => {
    const service = jasmine.createSpyObj<JobApplicationService>(
      'JobApplicationService',
      ['getAll', 'create', 'update', 'delete']
    );
    service.getAll.and.returnValue(of([]));

    await TestBed.configureTestingModule({
      imports: [AppComponent],
      providers: [
        provideHttpClient(),
        provideHttpClientTesting(),
        { provide: JobApplicationService, useValue: service }
      ]
    }).compileComponents();
  });

  it('requires company and role', () => {
    const fixture = TestBed.createComponent(AppComponent);
    const component = fixture.componentInstance;

    component.applicationForm.controls.company.setValue('');
    component.applicationForm.controls.role.setValue('');

    expect(component.applicationForm.controls.company.hasError('required')).toBeTrue();
    expect(component.applicationForm.controls.role.hasError('required')).toBeTrue();
  });

  it('rejects an applied date in the future', () => {
    const fixture = TestBed.createComponent(AppComponent);
    const component = fixture.componentInstance;

    component.applicationForm.controls.appliedDate.setValue('2099-12-31');

    expect(component.applicationForm.controls.appliedDate.hasError('futureDate')).toBeTrue();
  });

  it('accepts a valid application form', () => {
    const fixture = TestBed.createComponent(AppComponent);
    const component = fixture.componentInstance;

    component.applicationForm.setValue({
      company: 'Contoso',
      role: 'Developer',
      status: 'Applied',
      appliedDate: '2026-12-28',
      notes: 'Test'
    });

    expect(component.applicationForm.valid).toBeTrue();
  });
});
