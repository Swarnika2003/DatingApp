import { Component, inject, OnInit, signal } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { DatingAppService } from "./services/dating-app-service";
import { catchError } from "rxjs/internal/operators/catchError";
import { HttpClient } from "@angular/common/http";
import { CommonModule } from "@angular/common";

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [RouterOutlet, CommonModule],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App implements OnInit{
  protected readonly title = signal('DatingApp');
  users: any;


  constructor(private http: HttpClient) {
  }
  ngOnInit(): void {
    this.http.get('https://localhost:5001/api/DatingAppUsers').subscribe({
      next:response => this.users = response,
      error: error => console.log(error),
      complete: ()=> console.log("request has completed")
    })
  }

}

