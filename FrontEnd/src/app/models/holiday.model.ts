export interface HolidayDto {
  id?: string;           // Phải có Id kiểu string (vì BE dùng GUID)
  holidayName: string;
  date: string | Date;   // Dùng string để dễ format date từ API
  isPaid: boolean;
}