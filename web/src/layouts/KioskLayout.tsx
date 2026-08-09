import { Outlet, useParams } from "react-router-dom";

export default function KioskLayout() {
  const { kioskId } = useParams<{ kioskId: string }>();

  return (
    <div className="flex h-screen w-screen flex-col overflow-hidden bg-slate-950 text-slate-100 select-none">
      {/* Kiosk Sabit Üst Bar */}
      <header className="flex h-16 items-center justify-between border-b border-slate-800 bg-slate-900 px-6">
        <div className="flex items-center gap-4">
          <span className="rounded bg-emerald-500 px-3 py-1 text-lg font-black tracking-wider text-slate-950">
            SKIPLINE
          </span>
          <span className="text-sm font-medium text-slate-400">
            Kasa ID: <span className="uppercase text-slate-200">{kioskId}</span>
          </span>
        </div>

        <div className="flex items-center gap-2">
          <span className="h-2.5 w-2.5 rounded-full bg-emerald-500 animate-pulse" />
          <span className="text-xs font-semibold text-slate-300">ONLINE</span>
        </div>
      </header>

      {/* Dinamik Sayfa İçeriği */}
      <main className="relative flex-1 overflow-hidden">
        <Outlet />
      </main>
    </div>
  );
}
