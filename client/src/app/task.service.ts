import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Observable, throwError } from 'rxjs';
import { catchError } from 'rxjs/operators';

export interface Task {
  id?: string;
  title: string;
  description?: string;
  priority: 'נמוכה' | 'בינונית' | 'גבוהה';
  dueDate: string;
  status: 'ממתינה' | 'בתהליך' | 'הושלמה';
  createdAt?: string;
  updatedAt?: string;
}

export interface ApiError {
  error: string;
  code: string;
}

@Injectable({ providedIn: 'root' })
export class TaskService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = 'http://localhost:5000/api/tasks';

  getTasks(): Observable<Task[]> {
    return this.http.get<Task[]>(this.baseUrl).pipe(
      catchError(this.handleError('Failed to load tasks'))
    );
  }

  getTask(id: string): Observable<Task> {
    return this.http.get<Task>(`${this.baseUrl}/${id}`).pipe(
      catchError(this.handleError('Failed to load task'))
    );
  }

  createTask(task: Task): Observable<Task> {
    return this.http.post<Task>(this.baseUrl, task).pipe(
      catchError(this.handleError('Failed to create task'))
    );
  }

  updateTask(id: string, task: Task): Observable<Task> {
    return this.http.put<Task>(`${this.baseUrl}/${id}`, task).pipe(
      catchError(this.handleError('Failed to update task'))
    );
  }

  deleteTask(id: string): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`).pipe(
      catchError(this.handleError('Failed to delete task'))
    );
  }

  private handleError(defaultMessage: string) {
    return (error: HttpErrorResponse) => {
      console.error(`${defaultMessage}:`, error);
      const message = error.error?.error || defaultMessage;
      return throwError(() => ({ message, error }));
    };
  }
}
