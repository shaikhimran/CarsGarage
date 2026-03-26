export interface Customer {
  id: number;
  firstName: string;
  lastName: string;
  email: string;
  phone: string;
  address: string;
  vehicleRegistration: string;
  carMake: string;
  carModel: string;
  carYear: number;
  createdAt: string;
  updatedAt: string;
}

export interface CustomerCreateDto {
  firstName: string;
  lastName: string;
  email: string;
  phone: string;
  address: string;
  vehicleRegistration: string;
  carMake: string;
  carModel: string;
  carYear: number;
}

export interface CustomerUpdateDto extends CustomerCreateDto {
  id: number;
}

export interface PagedResult<T> {
  items: T[];
  totalCount: number;
  pageNumber: number;
  pageSize: number;
  totalPages: number;
}
