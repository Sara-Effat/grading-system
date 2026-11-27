export interface GradingRow {
  studentId: number;
  studentName: string;
  academicYear: string;
  term1: number | null;
  term2: number | null;
  total: number | null;
  grade: string | null;
}

export interface GradingPage {
  subjectId: number;
  subjectName: string;
  rows: GradingRow[];
  succeededCount: number;
  failedCount: number;
}

export interface SaveGrade {
  studentId: number;
  subjectId: number;
  term1: number;
  term2: number;
}
