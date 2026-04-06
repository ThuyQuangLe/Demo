import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import {  HolidayDto } from '../models/holiday.model';

@Injectable({
  providedIn: 'root'
})
export class HolidayService {
  private apiUrl = 'http://localhost:5009/api/Holidays'; // Đảm bảo đúng Port BE của bạn

  constructor(private http: HttpClient) { }

  getAll(): Observable<HolidayDto[]> {
    return this.http.get<HolidayDto[]>(this.apiUrl);
  }

  create(data: HolidayDto): Observable<any> {
    return this.http.post(`${this.apiUrl}/create`, data);
  }

  // HÀM SỬA: Lưu ý URL khớp với BE [HttpPut("update/{id}")]
  update(id: string, data: HolidayDto): Observable<any> {
    return this.http.put(`${this.apiUrl}/update/${id}`, data);
  }

  // HÀM XÓA: Lưu ý URL khớp với BE [HttpDelete("delete/{id}")]
  delete(id: string): Observable<any> {
    return this.http.delete(`${this.apiUrl}/delete/${id}`);
  }

  // HÀM XUẤT EXCEL: Quan trọng nhất là responseType: 'blob'
  exportExcel(): Observable<Blob> {
    return this.http.get(`${this.apiUrl}/export-excel`, { 
      responseType: 'blob' 
    });
  }
}