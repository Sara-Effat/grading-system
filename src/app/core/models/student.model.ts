export interface Student {
  id: number;
  name: string;
  nationalId: string;
  academicYearId: number;
  academicYear: string;
  grade: string | null;
}

export interface SaveStudent {
  name: string;
  nationalId: string;
  academicYearId: number;
}

export interface SubjectGrade {
  subject: string;
  term1: number;
  term2: number;
  total: number;
  grade: string;
}

export interface StudentGrades {
  studentId: number;
  studentName: string;
  academicYear: string;
  subjects: SubjectGrade[];
  totalMarks: number;
  maxMarks: number;
  overallGrade: string | null;
}
