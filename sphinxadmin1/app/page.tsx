import Image from "next/image";
import { LoginForm } from "@/components/login-form";
export default function Home() {
  return (
    <div className="min-w-full min-h-full border absolute top-0 left-0 flex flex-col justify-center items-center">
    <LoginForm/>
    </div>
  );
}
