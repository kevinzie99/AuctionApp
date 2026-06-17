import { getToken, baseUrl } from "../utils/config";
import type { Auction } from "../types/Types";

export const getAll = async () => {
  const response = await fetch(baseUrl + "auction", {
    method: "GET",
    headers: {
      "Content-Type": "application/json",
      Authorization: "Bearer " + getToken(),
    },
  });

  return await response.json();
};

export const getByTitle = async (title: string) => {
  const response = await fetch(baseUrl + "auction/title/" + title, {
    method: "GET",
    headers: {
      "Content-Type": "application/json",
      Authorization: "Bearer " + getToken(),
    },
  });

  return await response.json();
};

export const getById = async (id: number) => {
  const response = await fetch(baseUrl + "auction/id/" + id, {
    method: "GET",
    headers: {
      "Content-Type": "application/json",
      Authorization: "Bearer " + getToken(),
    },
  });

  return await response.json();
};

export const create = async (auction: Auction) => {
  const response = await fetch(baseUrl + "auction", {
    method: "POST",
    headers: {
      "Content-Type": "application/json",
      Authorization: "Bearer " + getToken(),
    },
    body: JSON.stringify(auction),
  });

  return response.ok;
};

export const update = async (auction: Auction, id : number) => {
  const response = await fetch(baseUrl + "auction/" + id, {
    method: "PUT",
    headers: {
      "Content-Type": "application/json",
      Authorization: "Bearer " + getToken(),
    },
    body: JSON.stringify(auction),
  });

  return response.ok;
};

export const deleteAuction = async (id : number) => {
  const response = await fetch(baseUrl + "auction/id/" + id, {
    method: "DELETE",
    headers: {
      "Content-Type": "application/json",
      Authorization: "Bearer " + getToken(),
    },
  
  });

  return response.ok;
};
