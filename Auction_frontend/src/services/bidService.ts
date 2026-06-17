import { getToken, baseUrl } from "../utils/config";
import type { Bid } from "../types/Types";

export const getByAuctionId = async (id: number) => {
  const response = await fetch(baseUrl + "bid/" + id, {
    method: "GET",
    headers: {
      "Content-Type": "application/json",
      Authorization: "Bearer " + getToken(),
    },
  });

  return await response.json();
};

export const getHighestBid = async (id: number) => {
  const response = await fetch(baseUrl + "bid/highest/" + id, {
    method: "GET",
    headers: {
      "Content-Type": "application/json",
      Authorization: "Bearer " + getToken(),
    },
  });

  return await response.json();
};

export const create = async (bid: Bid) => {
  const response = await fetch(baseUrl + "bid", {
    method: "POST",
    headers: {
      "Content-Type": "application/json",
      Authorization: "Bearer " + getToken(),
    },
    body: JSON.stringify(bid),
  });

  if (response.ok) {
    return { success: true, message: "" };
  } else {
    const message = await response.text();
    return { success: false, message };
  }
};
