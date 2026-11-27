import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormsModule, ReactiveFormsModule, Validators } from '@angular/forms';
import { GradingPage, GradingRow, SaveGrade } from '../../core/models/grade.model';
import { Lookup } from '../../core/models/lookup.model';
import { GradeService } from '../../core/services/grade.service';
import { LookupService } from '../../core/services/lookup.service';
import { getErrorMessage } from '../../core/utils/error.util';

@Component({
  selector: 'app-grading',
  standalone: true,
  imports: [FormsModule, ReactiveFormsModule],
  templateUrl: './grading.component.html',
  styleUrl: './grading.component.css'
})
export class GradingComponent implements OnInit {
  readonly maxMark = 30;   // نفس القيمة في الباك (GradeCalculator.MaxTermMark)

  subjects: Lookup[] = [];
  subjectId: number | null = null;
  page: GradingPage | null = null;

  loading = false;
  error = '';
  success = '';

  
  showForm = false;
  editingRow: GradingRow | null = null;
  saving = false;
  formError = '';

   form = this.fb.group({
    term1: [null as number | null, [
      Validators.required, Validators.min(0), Validators.max(this.maxMark),
      Validators.pattern(/^[0-9]+(\.[0-9]{1,2})?$/)
    ]],
    term2: [null as number | null, [
      Validators.required, Validators.min(0), Validators.max(this.maxMark),
      Validators.pattern(/^[0-9]+(\.[0-9]{1,2})?$/)
    ]]
  });

  constructor(
    private fb: FormBuilder,
    private gradeService: GradeService,
    private lookupService: LookupService
  ) {}

  ngOnInit(): void {
    this.lookupService.getSubjects().subscribe({
      next: data => {
        this.subjects = data;
        if (data.length > 0) {
          this.subjectId = data[0].id;   // نختار أول مادة تلقائياً
          this.load();
        }
      },
      error: err => (this.error = getErrorMessage(err))
    });
  }

  load(): void {
    if (this.subjectId === null) return;

    this.loading = true;
    this.error = '';

    this.gradeService.getBySubject(this.subjectId).subscribe({
      next: data => {
        this.page = data;
        this.loading = false;
      },
      error: err => {
        this.error = getErrorMessage(err);
        this.loading = false;
      }
    });
  }

  

  openEdit(row: GradingRow): void {
    this.editingRow = row;
    this.formError = '';
    this.form.reset({ term1: row.term1, term2: row.term2 });
    this.showForm = true;
  }

  closeForm(): void {
    this.showForm = false;
  }

  save(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }
    if (!this.editingRow || this.subjectId === null) return;

    const value = this.form.getRawValue();
    const payload: SaveGrade = {
      studentId: this.editingRow.studentId,
      subjectId: this.subjectId,
      term1: Number(value.term1),
      term2: Number(value.term2)
    };

    this.saving = true;
    this.formError = '';

    this.gradeService.save(payload).subscribe({
      next: () => {
        this.saving = false;
        this.showForm = false;
        this.showSuccess('Grades saved successfully');
        this.load();   
         },
      error: err => {
        this.saving = false;
        this.formError = getErrorMessage(err);
      }
    });
  }

  

  isInvalid(controlName: 'term1' | 'term2'): boolean {
    const c = this.form.controls[controlName];
    return c.invalid && (c.touched || c.dirty);
  }

  private showSuccess(message: string): void {
    this.success = message;
    setTimeout(() => (this.success = ''), 3000);
  }
}
