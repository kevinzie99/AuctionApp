import { useState, useEffect } from "react";
import { useNavigate } from "react-router-dom";
import { getAll, getByTitle, create } from "../services/auctionService";
import { getHighestBid } from "../services/bidService";
import type { Auction } from "../types/Types";
import { getUserName, getUserId, logout } from "../utils/config";
import AuctionCard from "../components/AuctionCard";
import "./AuctionsPage.css";

function AuctionsPage() {
  const [auctions, setAuctions] = useState<Auction[]>([]);
  const [search, setSearch] = useState("");
  const [highestBids, setHighestBids] = useState<Record<number, number>>({});
  const navigate = useNavigate();

  const [title, setTitle] = useState("");
  const [description, setDescription] = useState("");
  const [startingPrice, setStartingPrice] = useState("");
  const [startDate, setStartDate] = useState("");
  const [endDate, setEndDate] = useState("");
  const [createError, setCreateError] = useState("");

  useEffect(() => {
    const fetchAuctions = async () => {
      const data = await getAll();
      setAuctions(data);

      const bidsMap: Record<number, number> = {};
      for (const auction of data) {
        const highest = await getHighestBid(auction.id);
        if (highest) {
          bidsMap[auction.id] = highest.amount;
        }
      }
      setHighestBids(bidsMap);
    };
    fetchAuctions();
  }, []);

  const handleSearch = async () => {
    const data = await getByTitle(search);
    setAuctions(data);
  };

  const userName = getUserName();

  const handleLogout = () => {
    logout();
    navigate("/");
  };

  const myAuctions = auctions.filter((a) => a.userId === getUserId());
  const openAuctions = auctions.filter(
    (a) => new Date(a.endDate) > new Date()
  );

  const handleCreateAuction = async () => {
    const newAuction: Auction = {
      id: 0,
      title,
      description,
      startingPrice: Number(startingPrice),
      startDate,
      endDate,
      userId: getUserId(),
    };
    const success = await create(newAuction);
    if (success) {
      setCreateError("");
      setTitle("");
      setDescription("");
      setStartingPrice("");
      setStartDate("");
      setEndDate("");
      const data = await getAll();
      setAuctions(data);
    } else {
      setCreateError("Något gick fel, kontrollera fälten och försök igen");
    }
  };

  return (
    <div className="auctions-page">
      <button onClick={handleLogout} className="logout-button">
        Logga ut
      </button>
      <span className="user-name">{userName}</span>
      <h1>Auctions</h1>
      <div className="search-bar">
        <input
          type="text"
          value={search}
          onChange={(e) => setSearch(e.target.value)}
          placeholder="Sök på titel..."
        />
        <button onClick={handleSearch}>Sök</button>
      </div>
      <div className="auction-list">
        {openAuctions.map((auction) => (
          <AuctionCard
            key={auction.id}
            auction={auction}
            highestBid={highestBids[auction.id]}
          />
        ))}
      </div>

      <h2>Mina auktioner</h2>
      <div className="auction-list">
        {myAuctions.map((auction) => (
          <AuctionCard
            key={auction.id}
            auction={auction}
            highestBid={highestBids[auction.id]}
          />
        ))}
      </div>

      <h2>Skapa auktion</h2>
      <div className="create-form">
        <input
          type="text"
          value={title}
          onChange={(e) => setTitle(e.target.value)}
          placeholder="Titel"
        />
        <input
          type="text"
          value={description}
          onChange={(e) => setDescription(e.target.value)}
          placeholder="Beskrivning"
        />
        <input
          type="number"
          value={startingPrice}
          onChange={(e) => setStartingPrice(e.target.value)}
          placeholder="Startpris"
        />
        <label>Startdatum</label>
        <input
          type="date"
          value={startDate}
          onChange={(e) => setStartDate(e.target.value)}
        />
        <label>Slutdatum</label>
        <input
          type="date"
          value={endDate}
          onChange={(e) => setEndDate(e.target.value)}
        />
        {createError && <p className="error-text">{createError}</p>}
        <button onClick={handleCreateAuction}>Skapa</button>
      </div>
    </div>
  );
}

export default AuctionsPage;