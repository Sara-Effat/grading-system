import { AbstractControl, ValidationErrors } from '@angular/forms';

// بيرفض النص اللي كله مسافات. لو الخانة فاضية خالص بيسيبها لـ Validators.required
export function notBlank(control: AbstractControl): ValidationErrors | null {
  const value = control.value;
  if (typeof value !== 'string' || value.length === 0) return null;
  return value.trim().length === 0 ? { blank: true } : null;
}
