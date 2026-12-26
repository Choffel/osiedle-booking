export interface LoginRequest {
  email: string;
  password: string;
}

export interface LoginResponse {
  accessToken: string;
  refreshToken: string;
}

export interface RegisterRequest {
  firstName: string;
  lastName: string;
  email: string;
  password: string;
}

export interface BusinessRegisterRequest{
  name: string;
  description: string;
  city: string;
  street: string;
  houseNumber: string;
  postalCode: string;
}
