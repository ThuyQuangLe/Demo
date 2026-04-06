import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { HolidayService } from '../../services/holiday.service';
import { HolidayDto } from '../../models/holiday.model';

@Component({
  selector: 'app-holiday-list',
  templateUrl: './holiday-list.component.html',
  styleUrls: ['./holiday-list.component.css']
})
export class HolidayListComponent implements OnInit {
  holidays: HolidayDto[] = [];
  
  showModal = false;
  holidayForm: FormGroup;

  // --- 1. Thêm biến để quản lý trạng thái Sửa ---
  isEditMode = false;
  editingId: string | null = null;

  constructor(
    private holidayService: HolidayService,
    private fb: FormBuilder
  ) {
    this.holidayForm = this.fb.group({
      holidayName: ['', [Validators.required]],
      date: ['', [Validators.required]],
      isPaid: [false]
    });
  }

  ngOnInit(): void {
    this.loadHolidays();
  }

  loadHolidays() {
    this.holidayService.getAll().subscribe(res => this.holidays = res);
  }

  // --- 2. Logic Mở Modal Thêm mới ---
  openModal() {
    this.isEditMode = false;
    this.editingId = null;
    this.showModal = true;
    this.holidayForm.reset({ isPaid: false });
  }

  // --- 3. Logic Mở Modal để SỬA (Update) ---
  openEditModal(item: HolidayDto) {
    this.isEditMode = true;
    this.editingId = item.id!; // Lưu ID lại để tí nữa gọi API Update
    this.showModal = true;

    // Đổ dữ liệu cũ vào Form (Lưu ý: Format lại date nếu cần thiết)
    this.holidayForm.patchValue({
      holidayName: item.holidayName,
      date: item.date, // Đảm bảo định dạng yyyy-MM-dd để input date hiểu được
      isPaid: item.isPaid
    });
  }

  closeModal() {
    this.showModal = false;
  }

  // --- 4. Cập nhật hàm Lưu (Xử lý cả Thêm và Sửa) ---
  onSave() {
    if (this.holidayForm.valid) {
      const data: HolidayDto = this.holidayForm.value;
      
      if (this.isEditMode && this.editingId) {
        // TRƯỜNG HỢP SỬA (UPDATE)
        this.holidayService.update(this.editingId, data).subscribe({
          next: () => {
            alert('Cập nhật thành công!');
            this.finishAction();
          },
          error: () => alert('Có lỗi khi cập nhật!')
        });
      } else {
        // TRƯỜNG HỢP THÊM MỚI (CREATE)
        this.holidayService.create(data).subscribe({
          next: () => {
            alert('Thêm mới thành công!');
            this.finishAction();
          },
          error: () => alert('Có lỗi khi thêm mới!')
        });
      }
    } else {
      alert('Vui lòng nhập đầy đủ thông tin!');
    }
  }

  // Hàm phụ trợ để đóng modal và làm mới dữ liệu
  private finishAction() {
    this.closeModal();
    this.loadHolidays();
  }

  onDelete(id: string) {
    if(confirm('Bạn có chắc muốn xóa không?')) {
      this.holidayService.delete(id).subscribe(() => {
        alert('Xóa thành công!');
        this.loadHolidays(); 
      });
    }
  }

  onExportExcel() {
    this.holidayService.exportExcel().subscribe({
      next: (blob) => {
        const url = window.URL.createObjectURL(blob);
        const a = document.createElement('a');
        a.href = url;
        a.download = `Danh_Sach_Ngay_Le_${new Date().getTime()}.xlsx`;
        a.click();
        window.URL.revokeObjectURL(url);
      },
      error: (err) => alert('Không thể xuất file Excel!')
    });
  }
}