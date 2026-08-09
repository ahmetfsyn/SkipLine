import { useState, useMemo } from "react";
import { useNavigate, useParams } from "react-router-dom";
import {
  Trash2,
  ShoppingBag,
  Bell,
  CreditCard,
  Tag,
  ArrowRight,
  Scan,
  ShieldCheck,
  RotateCcw,
  AlertTriangle,
  Scale,
  CheckCircle2,
  XCircle,
} from "lucide-react";

// shadcn/ui Bileşen Importları
import { Button } from "@/components/ui/button";
import {
  Card,
  CardContent,
  CardHeader,
  CardTitle,
  CardFooter,
} from "@/components/ui/card";
import { Badge } from "@/components/ui/badge";
import { Alert, AlertDescription, AlertTitle } from "@/components/ui/alert";
import {
  Dialog,
  DialogContent,
  DialogHeader,
  DialogTitle,
  DialogDescription,
  DialogFooter,
} from "@/components/ui/dialog";
import { Input } from "@/components/ui/input";

// Güvenlik için ürün tipine 'weightGrams' eklendi
interface CartItem {
  id: string;
  name: string;
  barcode: string;
  price: number;
  quantity: number;
  category: string;
  unit: string;
  weightGrams: number; // Ürün başına ağırlık (Gram)
}

const INITIAL_ITEMS: CartItem[] = [
  {
    id: "1",
    name: "Sütaş Tam Yağlı Süt 1L",
    barcode: "8690504018001",
    price: 42.5,
    quantity: 2,
    category: "Süt & Kahvaltılık",
    unit: "Adet",
    weightGrams: 1030, // Ambalaj dahil ~1030g
  },
  {
    id: "2",
    name: "Eti Tutku Kakaolu Bisküvi 100g",
    barcode: "8690526010022",
    price: 18.0,
    quantity: 1,
    category: "Atıştırmalık",
    unit: "Adet",
    weightGrams: 105,
  },
  {
    id: "3",
    name: "Komili Sızma Zeytinyağı 1L",
    barcode: "8690504099912",
    price: 340.0,
    quantity: 1,
    category: "Temel Gıda",
    unit: "Adet",
    weightGrams: 920,
  },
];

export default function CartPage() {
  const navigate = useNavigate();
  const { kioskId } = useParams<{ kioskId: string }>();

  const [items, setItems] = useState<CartItem[]>(INITIAL_ITEMS);
  const [helpRequested, setHelpRequested] = useState(false);

  // Ürün Çıkarma Modalı Durumları
  const [selectedItemToRemove, setSelectedItemToRemove] =
    useState<CartItem | null>(null);
  const [scannedBarcodeForRemoval, setScannedBarcodeForRemoval] = useState("");
  const [removalError, setRemovalError] = useState("");

  // Simüle Edilen Hassas Ağırlık Sensörü Verisi (Gram)
  // Gerçek senaryoda bu değer Kiosk PLC/Scale WebSocket API'sinden gelir.
  const measuredWeightGrams = 3085; // Örn: Sensörün şu an okuduğu ağırlık

  // ================= HESAPLAMALAR =================
  const totalItemsCount = useMemo(
    () => items.reduce((sum, item) => sum + item.quantity, 0),
    [items],
  );

  const subtotal = useMemo(
    () => items.reduce((sum, item) => sum + item.price * item.quantity, 0),
    [items],
  );

  // Sepetteki Ürünlerin Toplam Beklenen Ağırlığı (Gram)
  const expectedTotalWeight = useMemo(
    () =>
      items.reduce((sum, item) => sum + item.weightGrams * item.quantity, 0),
    [items],
  );

  // Ağırlık Güvenlik Toleransı (±20 Gram Sensör Sapması)
  const isWeightVerified = useMemo(() => {
    if (items.length === 0) return true;
    return Math.abs(expectedTotalWeight - measuredWeightGrams) <= 20;
  }, [expectedTotalWeight, measuredWeightGrams, items.length]);

  const discount = subtotal > 200 ? 35.0 : 0;
  const grandTotal = Math.max(0, subtotal - discount);
  const vatIncluded = grandTotal * 0.1;

  // ================= AKSİYONLAR =================
  // Çıkarma Onayı (Barkod Doğrulaması)
  const handleConfirmRemoval = () => {
    if (!selectedItemToRemove) return;

    if (scannedBarcodeForRemoval.trim() !== selectedItemToRemove.barcode) {
      setRemovalError("Barkod eşleşmedi! Lütfen doğru ürünü okutun.");
      return;
    }

    setItems((prev) =>
      prev
        .map((item) => {
          if (item.id === selectedItemToRemove.id) {
            return { ...item, quantity: item.quantity - 1 };
          }
          return item;
        })
        .filter((item) => item.quantity > 0),
    );

    // Modal Temizliği
    setSelectedItemToRemove(null);
    setScannedBarcodeForRemoval("");
    setRemovalError("");
  };

  const clearCart = () => {
    setItems([]);
  };

  return (
    <div className="flex h-full w-full flex-col bg-slate-950 p-6 text-slate-100">
      <div className="grid h-full w-full grid-cols-1 gap-6 overflow-hidden lg:grid-cols-12">
        {/* ================= SOL SÜTUN: OKUTULAN ÜRÜNLER (8 / 12) ================= */}
        <Card className="flex flex-col overflow-hidden border-slate-800 bg-slate-900/60 backdrop-blur-md lg:col-span-8">
          <CardHeader className="flex flex-row items-center justify-between border-b border-slate-800 pb-4">
            <div className="flex items-center gap-3">
              <div className="flex h-10 w-10 items-center justify-center rounded-xl bg-emerald-500/10 text-emerald-400">
                <ShoppingBag className="h-5 w-5" />
              </div>
              <div>
                <CardTitle className="text-xl font-bold tracking-tight text-slate-100">
                  Sepetteki Ürünler
                </CardTitle>
                <p className="text-xs text-slate-400">
                  Toplam {totalItemsCount} adet ürün okutuldu
                </p>
              </div>
            </div>

            <div className="flex items-center gap-3">
              <div className="hidden items-center gap-2 rounded-lg border border-slate-800 bg-slate-950 px-3 py-1.5 text-xs text-slate-400 sm:flex">
                <Scan className="h-4 w-4 animate-pulse text-emerald-400" />
                <span>Barkod Okuyucu Aktif</span>
              </div>

              {items.length > 0 && (
                <Button
                  variant="destructive"
                  size="sm"
                  onClick={clearCart}
                  className="bg-rose-500/10 text-rose-400 border border-rose-500/20 hover:bg-rose-500/20"
                >
                  <RotateCcw className="mr-1.5 h-3.5 w-3.5" />
                  Sepeti Temizle
                </Button>
              )}
            </div>
          </CardHeader>

          <CardContent className="mt-4 flex-1 overflow-y-auto pr-1 space-y-3 custom-scrollbar">
            {items.length === 0 ? (
              <div className="flex h-full flex-col items-center justify-center rounded-xl border border-dashed border-slate-800 p-8 text-center">
                <Scan className="h-16 w-16 text-slate-700 animate-bounce" />
                <h3 className="mt-4 text-lg font-bold text-slate-300">
                  Sepetiniz Boş
                </h3>
                <p className="mt-1 text-sm text-slate-500">
                  Ürününüzü tarayıcı kapağına yaklaştırarak okutunuz.
                </p>
              </div>
            ) : (
              items.map((item) => (
                <div
                  key={item.id}
                  className="flex items-center justify-between rounded-xl border border-slate-800/80 bg-slate-900 p-4 transition hover:border-slate-700"
                >
                  {/* Ürün Detayları */}
                  <div className="flex items-center gap-4">
                    <div className="flex h-14 w-14 items-center justify-center rounded-lg border border-slate-800 bg-slate-950 text-slate-400">
                      <ShoppingBag className="h-6 w-6 text-slate-500" />
                    </div>
                    <div>
                      <h3 className="font-semibold text-slate-100">
                        {item.name}
                      </h3>
                      <div className="mt-1 flex items-center gap-2 text-xs text-slate-400">
                        <Badge
                          variant="outline"
                          className="border-slate-800 font-mono text-[11px] text-slate-300"
                        >
                          {item.barcode}
                        </Badge>
                        <span>•</span>
                        <span>{item.category}</span>
                        <span>•</span>
                        <span className="text-slate-400">
                          {item.weightGrams}g / adet
                        </span>
                      </div>
                      <div className="mt-1 text-xs text-emerald-400">
                        Birim: {item.price.toFixed(2)} ₺
                      </div>
                    </div>
                  </div>

                  {/* Adet ve İşlemler */}
                  <div className="flex items-center gap-6">
                    <div className="text-right">
                      <div className="text-xs text-slate-400">
                        Adet:{" "}
                        <span className="font-bold text-slate-100">
                          {item.quantity}
                        </span>
                      </div>
                      <div className="text-lg font-black text-slate-100">
                        {(item.price * item.quantity).toFixed(2)} ₺
                      </div>
                    </div>

                    {/* Çıkarma Butonu (Rescan Modalı Tetikler) */}
                    <Button
                      variant="ghost"
                      size="icon"
                      onClick={() => setSelectedItemToRemove(item)}
                      className="h-10 w-10 text-slate-500 hover:bg-rose-500/10 hover:text-rose-400"
                      title="Ürünü Çıkar"
                    >
                      <Trash2 className="h-5 w-5" />
                    </Button>
                  </div>
                </div>
              ))
            )}
          </CardContent>

          {/* Torbalama Alanı Güvenlik Bandı */}
          <CardFooter className="mt-auto pt-4 flex-col gap-2">
            {!isWeightVerified && items.length > 0 ? (
              <Alert
                variant="destructive"
                className="border-rose-500/50 bg-rose-500/10 text-rose-300"
              >
                <AlertTriangle className="h-5 w-5" />
                <AlertTitle className="font-bold">
                  Ağırlık Doğrulama Hatası!
                </AlertTitle>
                <AlertDescription className="text-xs text-rose-200">
                  Torbalama alanındaki ağırlık uyuşmuyor! Beklenen:{" "}
                  <b>{expectedTotalWeight}g</b> | Ölçülen:{" "}
                  <b>{measuredWeightGrams}g</b>. Lütfen tüm ürünleri sağ
                  taraftaki hassas alana yerleştiriniz.
                </AlertDescription>
              </Alert>
            ) : (
              <div className="flex w-full items-center justify-between rounded-xl bg-slate-950/80 px-4 py-3 border border-slate-800/50 text-xs text-slate-400">
                <div className="flex items-center gap-2">
                  <Scale className="h-4 w-4 text-emerald-400" />
                  <span>
                    Torbalama Hassas Ağırlık Sensörü:{" "}
                    <strong className="text-emerald-400">
                      Doğrulandı ({measuredWeightGrams}g)
                    </strong>
                  </span>
                </div>
                <div className="flex items-center gap-1 text-slate-500">
                  <ShieldCheck className="h-4 w-4 text-emerald-400" />
                  <span>Güvenli Bölge</span>
                </div>
              </div>
            )}
          </CardFooter>
        </Card>

        {/* ================= SAĞ SÜTUN: ÖZET & ÖDEME (4 / 12) ================= */}
        <Card className="flex flex-col justify-between border-slate-800 bg-slate-900 p-2 lg:col-span-4">
          <CardHeader>
            <CardTitle className="border-b border-slate-800 pb-4 text-xl font-bold text-slate-100">
              Sipariş Özeti
            </CardTitle>
          </CardHeader>

          <CardContent className="space-y-4">
            <div className="flex justify-between text-sm text-slate-400">
              <span>Ara Toplam</span>
              <span className="font-mono text-slate-200">
                {subtotal.toFixed(2)} ₺
              </span>
            </div>

            {discount > 0 && (
              <div className="flex justify-between text-sm text-emerald-400">
                <span className="flex items-center gap-1.5">
                  <Tag className="h-4 w-4" /> SkipLine Kulüp İndirimi
                </span>
                <span className="font-mono font-semibold">
                  -{discount.toFixed(2)} ₺
                </span>
              </div>
            )}

            <div className="flex justify-between text-xs text-slate-500">
              <span>Dahil Edilen KDV (%10)</span>
              <span className="font-mono">{vatIncluded.toFixed(2)} ₺</span>
            </div>

            <div className="border-t border-slate-800 pt-4">
              <div className="flex items-baseline justify-between">
                <span className="text-base font-medium text-slate-300">
                  Ödenecek Tutar
                </span>
                <div className="text-right">
                  <span className="text-3xl font-black text-emerald-400 tracking-tight">
                    {grandTotal.toFixed(2)}
                  </span>
                  <span className="ml-1 text-lg font-bold text-emerald-400">
                    ₺
                  </span>
                </div>
              </div>
            </div>

            <div className="rounded-xl border border-emerald-500/20 bg-emerald-500/5 p-4 text-xs text-emerald-300">
              <p className="font-semibold">💡 Günün Kampanyası</p>
              <p className="mt-1 text-slate-400">
                200 TL ve üzeri alışverişlerinizde anında 35 TL indirim
                uygulandı!
              </p>
            </div>
          </CardContent>

          <CardFooter className="flex-col space-y-3 pt-6">
            <Button
              variant="outline"
              onClick={() => setHelpRequested(!helpRequested)}
              className={`w-full h-12 text-sm font-bold border-slate-700 ${
                helpRequested
                  ? "border-amber-500/50 bg-amber-500/20 text-amber-300 animate-pulse"
                  : "bg-slate-800 text-slate-300 hover:bg-slate-700"
              }`}
            >
              <Bell className="mr-2 h-5 w-5" />
              {helpRequested
                ? "Personel Çağrıldı..."
                : "Personel Çağır / Yardım"}
            </Button>

            {/* Ağırlık Doğrulanmadıysa veya Sepet Boşsa Buton Kilitlenir */}
            <Button
              disabled={items.length === 0 || !isWeightVerified}
              onClick={() => navigate(`/kiosk/${kioskId}/payment`)}
              className="w-full h-14 bg-emerald-500 text-base font-black text-slate-950 shadow-lg shadow-emerald-500/20 hover:bg-emerald-400 disabled:opacity-40"
            >
              <CreditCard className="mr-2 h-5 w-5" />
              <span>ÖDEMEYE GEÇ</span>
              <ArrowRight className="ml-2 h-5 w-5" />
            </Button>
          </CardFooter>
        </Card>
      </div>

      {/* ================= ÜRÜN ÇIKARMA GÜVENLİK MODALI (DIALOG) ================= */}
      <Dialog
        open={!!selectedItemToRemove}
        onOpenChange={(open) => {
          if (!open) {
            setSelectedItemToRemove(null);
            setScannedBarcodeForRemoval("");
            setRemovalError("");
          }
        }}
      >
        <DialogContent className="border-slate-800 bg-slate-900 text-slate-100 sm:max-w-md">
          <DialogHeader>
            <DialogTitle className="flex items-center gap-2 text-lg font-bold text-rose-400">
              <AlertTriangle className="h-5 w-5" /> Ürün Çıkarma Doğrulaması
            </DialogTitle>
            <DialogDescription className="text-slate-400 text-xs">
              Güvenlik gereği sepetingizden ürün çıkarabilmek için ilgili ürünü{" "}
              <b>okuyucuya tekrar okutmanız</b> gerekmektedir.
            </DialogDescription>
          </DialogHeader>

          {selectedItemToRemove && (
            <div className="my-4 rounded-lg border border-slate-800 bg-slate-950 p-4">
              <p className="text-sm font-medium text-slate-200">
                {selectedItemToRemove.name}
              </p>
              <p className="text-xs text-slate-500 font-mono mt-1">
                Beklenen Barkod: {selectedItemToRemove.barcode}
              </p>

              <div className="mt-4 space-y-2">
                <label className="text-xs text-slate-400">
                  Barkodu Okutun veya Manuel Girin:
                </label>
                <Input
                  autoFocus
                  placeholder="Barkod okutuluyor..."
                  value={scannedBarcodeForRemoval}
                  onChange={(e) => {
                    setScannedBarcodeForRemoval(e.target.value);
                    setRemovalError("");
                  }}
                  className="border-slate-700 bg-slate-900 font-mono text-emerald-400"
                />
                {removalError && (
                  <p className="text-xs text-rose-400 flex items-center gap-1 mt-1">
                    <XCircle className="h-3.5 w-3.5" /> {removalError}
                  </p>
                )}
              </div>
            </div>
          )}

          <DialogFooter className="gap-2 sm:justify-end">
            <Button
              variant="outline"
              onClick={() => setSelectedItemToRemove(null)}
              className="border-slate-700 text-slate-300"
            >
              İptal
            </Button>
            <Button
              onClick={handleConfirmRemoval}
              className="bg-rose-600 hover:bg-rose-500 text-white font-bold"
            >
              <CheckCircle2 className="mr-1.5 h-4 w-4" /> Çıkarmayı Onayla
            </Button>
          </DialogFooter>
        </DialogContent>
      </Dialog>
    </div>
  );
}
