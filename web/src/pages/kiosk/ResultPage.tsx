import { useNavigate, useParams } from "react-router-dom";

export default function ResultPage() {
  const navigate = useNavigate();
  const { kioskId } = useParams();

  return (
    <div className="p-8 text-center">
      <h2 className="text-3xl font-bold text-emerald-400 mb-4">
        İşlem Başarılı!
      </h2>
      <button
        onClick={() => navigate(`/kiosk/${kioskId}`)}
        className="rounded bg-slate-800 px-6 py-3 font-bold text-white"
      >
        Ana Sayfaya Dön
      </button>
    </div>
  );
}
