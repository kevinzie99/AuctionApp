export interface User {
  id: number;
  name: string;
  email: string;
  password: string;
}

export interface Auction {
  id: number;
  title: string;
  description: string;
  startingPrice: number;
  startDate: string;
  endDate: string;
  userId: number;
}

export interface Bid {
  id: number;
  amount: number;
  date: string;
  userId: number;
  auctionId: number;
}

export interface JWT {
  token: string;
  name: string;
  id: number;
}

export interface LoginUser {
  email: string;
  password: string;
}

