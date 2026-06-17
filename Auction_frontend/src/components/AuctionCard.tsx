import { useNavigate } from "react-router-dom";
import type { Auction } from "../types/Types";
import "./AuctionCard.css";

interface AuctionCardProps {
  auction: Auction;
  highestBid?: number;
}

function AuctionCard({ auction, highestBid }: AuctionCardProps) {
  const navigate = useNavigate();

  return (
    <div className="auction-card">
      <h2>{auction.title}</h2>
      <p>{auction.description}</p>
      <p>Startpris: {auction.startingPrice}</p>
      <p>Högsta bud: {highestBid ? `${highestBid} kr` : "Inga bud än"}</p>
      <button onClick={() => navigate(`/auctions/${auction.id}`)}>
        Visa
      </button>
    </div>
  );
}

export default AuctionCard;