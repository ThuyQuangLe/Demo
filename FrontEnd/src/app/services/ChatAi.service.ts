// chat-ai.service.ts
import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class ChatAiService {
  private apiUrl = 'http://localhost:5009/api/Ai/chat';

  constructor(private http: HttpClient) { }

  sendMessage(question: string): Observable<any> {
    
    return this.http.post<any>(this.apiUrl, JSON.stringify(question), {
      headers: { 'Content-Type': 'application/json' }
    });
  }
}