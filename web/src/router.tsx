import { createBrowserRouter, Navigate } from "react-router-dom";
import KioskLayout from "@/layouts/KioskLayout";
import WelcomePage from "@/pages/kiosk/WelcomePage";
import CartPage from "@/pages/kiosk/CartPage";
import PaymentPage from "@/pages/kiosk/PaymentPage";
import ResultPage from "@/pages/kiosk/ResultPage";

export const router = createBrowserRouter([
  {
    path: "/",
    // Doğrudan varsayılan terminale yönlendir
    element: <Navigate to="/kiosk/terminal-1" replace />,
  },
  {
    path: "/kiosk/:kioskId",
    element: <KioskLayout />,
    children: [
      {
        index: true, // 1. Karşılama Ekranı (/kiosk/terminal-1)
        element: <WelcomePage />,
      },
      {
        path: "cart", // 2. Tarama & Sepet Ekranı (/kiosk/terminal-1/cart)
        element: <CartPage />,
      },
      {
        path: "payment", // 3. Ödeme Yönlendirme Ekranı (/kiosk/terminal-1/payment)
        element: <PaymentPage />,
      },
      {
        path: "result", // 4. Teşekkür & Fiş Ekranı (/kiosk/terminal-1/result)
        element: <ResultPage />,
      },
    ],
  },
  {
    // Tanımsız tüm rotaları ana sayfaya yönlendir
    path: "*",
    element: <Navigate to="/" replace />,
  },
]);
