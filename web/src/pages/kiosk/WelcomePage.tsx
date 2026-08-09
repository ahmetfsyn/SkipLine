import { useNavigate, useParams } from "react-router-dom";

export default function WelcomePage() {
  const navigate = useNavigate();
  const { kioskId } = useParams();

  return (
    <div
      onClick={() => navigate(`/kiosk/${kioskId}/cart`)}
      className="flex h-full flex-col items-center justify-center cursor-pointer text-center p-8"
    >
      <h1 className="text-4xl font-bold text-white mb-4">Hoş Geldiniz</h1>
      <p className="text-slate-400 text-lg">
        Alışverişe başlamak için ekrana dokunun veya ürün okutun
      </p>
    </div>
  );
}
