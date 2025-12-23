import { HttpClient } from "@angular/common/http";
import {inject, Injectable } from '@angular/core';

@Injectable({
  providedIn: 'root',
})
export class DatingAppService {
  http= inject (HttpClient);

  getDatingAppFromApi(){
    return this.http.get('https://localhost:5001/api/DatingAppUsers')
  }
}

