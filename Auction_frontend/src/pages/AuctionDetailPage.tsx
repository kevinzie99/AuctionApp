import { useState, useEffect } from "react";
import { useParams, useNavigate } from "react-router-dom";
import { getById } from "../services/auctionService";
import {
  getByAuctionId,
  getHighestBid,
  create as createBid,
} from "../services/bidService";
import type { Auction, Bid } from "../types/Types";
import { getUserId } from "../utils/config";
import "./AuctionDetailPage.css";

function AuctionDetailPage() {
  const { id } = useParams();
  const navigate = useNavigate();
  const [auction, setAuction] = useState<Auction | null>(null);
  const [bids, setBids] = useState<Bid[]>([]);
  const [highestBid, setHighestBid] = useState<Bid | null>(null);
  const [amount, setAmount] = useState("");
  const [error, setError] = useState("");

  useEffect(() => {
    const fetchData = async () => {
      const auctionData = await getById(Number(id));
      setAuction(auctionData);
      const bidsData = await getByAuctionId(Number(id));
      setBids(bidsData);
      const highestBidData = await getHighestBid(Number(id));
      setHighestBid(highestBidData);
    };
    fetchData();
  }, [id]);

  const handleBid = async () => {
  const bid: Bid = {
    id: 0,
    amount: Number(amount),
    date: new Date().toISOString(),
    userId: getUserId(),
    auctionId: Number(id),
  };
  const result = await createBid(bid);
  if (result.success) {
    setError("");
    setAmount("");
    const bidsData = await getByAuctionId(Number(id));
    setBids(bidsData);
    const highestBidData = await getHighestBid(Number(id));
    setHighestBid(highestBidData);
  } else {
    setError(result.message);
  }
};

  const isOwner = auction?.userId === getUserId();

  return (
    <div className="auction-detail-page">
      <button onClick={() => navigate("/auctions")} className="back-button">
        ←
      </button>

      {auction && (
        <div className="auction-info">
          <h1>{auction.title}</h1>
          <p className="description">{auction.description}</p>
          <div className="price-row">
            <span>Startpris: {auction.startingPrice} kr</span>
            <span>Slutar: {auction.endDate}</span>
          </div>
        </div>
      )}

      <div className="highest-bid-banner">
        Högsta bud: {highestBid ? `${highestBid.amount} kr` : "Inga bud än"}
      </div>

      {!isOwner && (
        <div className="bid-form">
          <input
            type="number"
            value={amount}
            onChange={(e) => setAmount(e.target.value)}
            placeholder="Ditt bud..."
          />
          <button onClick={handleBid}>Lägg bud</button>
          {error && <p className="error-text">{error}</p>}
        </div>
      )}

      <h2>Alla bud</h2>
      <div className="bid-list">
        {bids.map((bid) => (
          <div key={bid.id} className="bid-item">
            <span className="bid-amount">{bid.amount} kr</span>
            <span className="bid-date">{bid.date}</span>
          </div>
        ))}
      </div>
    </div>
  );
}

export default AuctionDetailPage;