import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { Task, TaskService } from './task.service';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './app.component.html',
  styleUrls: ['./app.component.css']
})
export class AppComponent implements OnInit {
  taskService = inject(TaskService);
  fb = inject(FormBuilder);

  taskForm!: FormGroup;
  tasks: Task[] = [];
  loading = false;
  submitting = false;
  errorMessage = '';
  successMessage = '';
  editingTaskId: string | null = null;

  ngOnInit(): void {
    this.initForm();
    this.loadTasks();
  }

  initForm(): void {
    this.taskForm = this.fb.group({
      title: ['', Validators.required],
      description: [''],
      priority: ['בינונית', Validators.required],
      dueDate: ['', Validators.required],
      status: ['ממתינה', Validators.required]
    });
  }

  loadTasks(): void {
    this.loading = true;
    this.taskService.getTasks().subscribe({
      next: (tasks) => {
        this.tasks = tasks;
        this.loading = false;
      },
      error: (err) => {
        this.loading = false;
        this.errorMessage = 'שגיאה בטעינת משימות';
      }
    });
  }

  onSubmit(): void {
    if (this.taskForm.invalid) return;

    this.submitting = true;
    const taskData: Task = this.taskForm.value;

    const operation = this.editingTaskId
      ? this.taskService.updateTask(this.editingTaskId, taskData)
      : this.taskService.createTask(taskData);

    operation.subscribe({
      next: () => {
        this.successMessage = this.editingTaskId ? 'עודכן!' : 'נוסף!';
        this.resetForm();
        this.loadTasks();
        setTimeout(() => this.successMessage = '', 2000);
      },
      error: () => {
        this.submitting = false;
        this.errorMessage = 'שגיאה בשמירה';
      }
    });
  }

  editTask(task: Task): void {
    this.editingTaskId = task.id || null;
    this.taskForm.patchValue({
      title: task.title,
      description: task.description || '',
      priority: task.priority,
      dueDate: task.dueDate.split('T')[0],
      status: task.status
    });
  }

  deleteTask(id: string | undefined): void {
    if (!id || !confirm('בטוח שברצונך למחוק?')) return;

    this.taskService.deleteTask(id).subscribe({
      next: () => {
        this.successMessage = 'נמחק!';
        this.loadTasks();
        setTimeout(() => this.successMessage = '', 2000);
      },
      error: () => {
        this.errorMessage = 'שגיאה במחיקה';
      }
    });
  }

  cancelEdit(): void {
    this.resetForm();
  }

  resetForm(): void {
    this.editingTaskId = null;
    this.taskForm.reset({
      title: '',
      description: '',
      priority: 'בינונית',
      dueDate: '',
      status: 'ממתינה'
    });
    this.submitting = false;
  }
}
