export type ApplicationStatus = 'Applied' | 'Interview' | 'Offer' | 'Rejected';

export interface JobApplication {
  id: number;
  company: string;
  role: string;
  status: ApplicationStatus;
  appliedDate: string;
  notes?: string | null;
}

export interface JobApplicationRequest {
  company: string;
  role: string;
  status: ApplicationStatus;
  appliedDate: string;
  notes?: string | null;
}
