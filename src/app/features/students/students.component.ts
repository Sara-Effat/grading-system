import { Component, OnDestroy, OnInit } from '@angular/core';
import { FormBuilder, FormsModule, ReactiveFormsModule, Validators } from '@angular/forms';
import { Subject, Subscription, catchError, debounceTime, of, switchMap, tap } from 'rxjs';
import { Lookup } from '../../core/models/lookup.model';
import { LookupService } from '../../core/services/lookup.service';
import { StudentService } from '../../core/services/student.service';
import { getErrorMessage } from '../../core/utils/error.util';
import { SaveStudent, Student, StudentGrades } from '../../core/models/student.model';
import { notBlank } from '../../core/utils/validators.util';

@Component({
  selector: 'app-students',
  standalone: true,
  imports: [FormsModule, ReactiveFormsModule],
  templateUrl: './students.component.html',
  styleUrl: './students.component.css'
})
export class StudentsComponent implements OnInit, OnDestroy {
  students: Student[] = [];
  academicYears: Lookup[] = [];

  search = '';
  loading = false;
  error = '';
  success = '';

  //  الإضافة / التعديل
  showForm = false;
  editingId: number | null = null;   // null = إضافة، رقم = تعديل
  saving = false;
  formError = '';

  //  تأكيد الحذف
  studentToDelete: Student | null = null;
  deleting = false;

    //  درجات الطالب
  showGrades = false;
  gradesLoading = false;
  gradesError = '';
  studentGrades: StudentGrades | null = null;

  form = this.fb.group({
      name: ['', [
      Validators.required, notBlank, Validators.maxLength(100),
      Validators.pattern(/^[\p{L}\p{M} .'\-]+$/u)
    ]],
    nationalId: ['', [Validators.required, Validators.pattern(/^[0-9]{14}$/)]],
    academicYearId: [null as number | null, [Validators.required]]
  });

  private search$ = new Subject<string>();
  private load$ = new Subject<void>();
  private searchSub?: Subscription;
  private loadSub?: Subscription;

  constructor(
    private fb: FormBuilder,
    private studentService: StudentService,
    private lookupService: LookupService
  ) {}

  ngOnInit(): void {
    // كل طلب تحميل جديد بيلغي القديم لو لسه ما رجعش
    this.loadSub = this.load$
      .pipe(
        tap(() => {
          this.loading = true;
          this.error = '';
        }),
        switchMap(() =>
          this.studentService.getAll(this.search).pipe(
            // الـ catchError جوه switchMap عشان لو حصل خطأ الـ stream ميموتش ويفضل البحث شغال
            catchError(err => {
              this.error = getErrorMessage(err);
              return of(null);
            })
          )
        )
      )
      .subscribe(data => {
        if (data) this.students = data;
        this.loading = false;
      });

    this.searchSub = this.search$
      .pipe(debounceTime(300))
      .subscribe(() => this.load());

    this.load();

    this.lookupService.getAcademicYears().subscribe({
      next: data => (this.academicYears = data),
      error: err => (this.error = getErrorMessage(err))
    });
  }

  ngOnDestroy(): void {
    this.searchSub?.unsubscribe();
    this.loadSub?.unsubscribe();
  }

  onSearchChange(): void {
    this.search$.next(this.search);
  }

   load(): void {
    this.load$.next();
  }

  // ---------- إضافة / تعديل ----------

  openAdd(): void {
    this.editingId = null;
    this.formError = '';
    this.form.reset({ name: '', nationalId: '', academicYearId: null });
    this.showForm = true;
  }

  openEdit(student: Student): void {
    this.editingId = student.id;
    this.formError = '';
    this.form.reset({
      name: student.name,
      nationalId: student.nationalId,
      academicYearId: student.academicYearId
    });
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

    const value = this.form.getRawValue();
    const payload: SaveStudent = {
      name: value.name!.trim(),
      nationalId: value.nationalId!,
      academicYearId: value.academicYearId!
    };

    this.saving = true;
    this.formError = '';

    const request$ = this.editingId === null
      ? this.studentService.create(payload)
      : this.studentService.update(this.editingId, payload);

    request$.subscribe({
      next: () => {
        const wasEdit = this.editingId !== null;
        this.saving = false;
        this.showForm = false;
        this.showSuccess(wasEdit ? 'Student updated successfully' : 'Student added successfully');
        this.load();
      },
            error: err => {
        this.saving = false;

        // 409 عندنا معناها دايماً رقم قومي مكرر، فنربطها بالخانة نفسها
        if (err?.status === 409) {
          const control = this.form.controls.nationalId;
          control.setErrors({ duplicate: true });
          control.markAsTouched();
        } else {
          this.formError = getErrorMessage(err);
        }
      }
    });
  }

  // ---------- حذف ----------

  askDelete(student: Student): void {
    this.studentToDelete = student;
  }

  cancelDelete(): void {
    this.studentToDelete = null;
  }

  confirmDelete(): void {
    if (!this.studentToDelete) return;

    this.deleting = true;
    this.studentService.delete(this.studentToDelete.id).subscribe({
      next: () => {
        this.deleting = false;
        this.studentToDelete = null;
        this.showSuccess('Student deleted successfully');
        this.load();
      },
      error: err => {
        this.deleting = false;
        this.studentToDelete = null;
        this.error = getErrorMessage(err);
      }
    });
  }
  // ---------- عرض الدرجات ----------

  openGrades(student: Student): void {
    this.showGrades = true;
    this.gradesLoading = true;
    this.gradesError = '';
    this.studentGrades = null;

    this.studentService.getGrades(student.id).subscribe({
      next: data => {
        this.studentGrades = data;
        this.gradesLoading = false;
      },
      error: err => {
        this.gradesError = getErrorMessage(err);
        this.gradesLoading = false;
      }
    });
  }

  closeGrades(): void {
    this.showGrades = false;
  }
  // ---------- مساعدات ----------

  isInvalid(controlName: 'name' | 'nationalId' | 'academicYearId'): boolean {
    const c = this.form.controls[controlName];
    return c.invalid && (c.touched || c.dirty);
  }

  private showSuccess(message: string): void {
    this.success = message;
    setTimeout(() => (this.success = ''), 3000);
  }
}
