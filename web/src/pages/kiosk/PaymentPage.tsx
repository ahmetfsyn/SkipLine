import { useNavigate, useParams } from "react-router-dom";

export default function PaymentPage() {
  const navigate = useNavigate();
  const { kioskId } = useParams();

  return (
    <div className="p-8">
      <h2 className="text-2xl font-bold mb-4">Ödeme Adımı</h2>
      <button
        onClick={() => navigate(`/kiosk/${kioskId}/success`)}
        className="rounded bg-emerald-500 px-6 py-3 font-bold text-slate-950"
      >
        Ödemeyi Tamamla
      </button>
    </div>
  );
}
