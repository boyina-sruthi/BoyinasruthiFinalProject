import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

export interface Message {
  id: number;
  senderId: number;
  senderName: string;
  receiverId: number;
  receiverName: string;
  reservationId?: number;
  content: string;
  sentAt: string;
}

export interface CreateMessage {
  receiverId: number;
  reservationId?: number;
  content: string;
}

@Injectable({
  providedIn: 'root'
})
export class MessageService {
  private apiUrl = 'https://localhost:54743/api/messagesapi';

  constructor(private http: HttpClient) { }

  getInbox(): Observable<Message[]> {
    return this.http.get<Message[]>(`${this.apiUrl}/inbox`);
  }

  getSent(): Observable<Message[]> {
    return this.http.get<Message[]>(`${this.apiUrl}/sent`);
  }

  send(message: CreateMessage): Observable<any> {
    return this.http.post(this.apiUrl, message);
  }

  reply(id: number, content: string): Observable<any> {
    return this.http.post(`${this.apiUrl}/${id}/reply`, { content });
  }

  getById(id: number): Observable<Message> {
    return this.http.get<Message>(`${this.apiUrl}/${id}`);
  }
}
