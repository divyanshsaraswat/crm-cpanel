'use client'
import '@/public/css/admin.css';
// import {RadialChart} from '@/components/charts';
import {motion} from 'framer-motion';
import { Payment, columns } from "./columns"
import { DataTable } from "./data-table"
import {
    Avatar,
    AvatarFallback,
    AvatarImage,
  } from "@/components/ui/avatar";
  import {
    DropdownMenu,
    DropdownMenuContent,
    DropdownMenuItem,
    DropdownMenuLabel,
    DropdownMenuSeparator,
    DropdownMenuTrigger,
  } from "@/components/ui/dropdown-menu";
  import {
    Card,
    CardContent,
    CardDescription,
    CardFooter,
    CardHeader,
    CardTitle,
  } from "@/components/ui/card";
  import {
    Dialog,
    DialogContent,
    DialogDescription,
    DialogHeader,
    DialogTitle,
    DialogTrigger,
  } from "@/components/ui/dialog";
  import {
    Drawer,
    DrawerClose,
    DrawerContent,
    DrawerDescription,
    DrawerFooter,
    DrawerHeader,
    DrawerTitle,
    DrawerTrigger,
  } from "@/components/ui/drawer";
  import {
    Popover,
    PopoverContent,
    PopoverTrigger,
  } from "@/components/ui/popover";
  
  
import { ChevronRight,Menu,MenuIcon,Moon,Navigation,Sun } from "lucide-react";
import { Button } from "@/components/ui/button";
import { useState } from "react";
import Image from "next/image";
import localFont from 'next/font/local';
const myFont = localFont({
  src: '../../Mechsuit.otf',
  display: 'swap',
})
// function Message(){
//     return(
//         <div>
//             <div></div>
//             <div>
//                 <div></div>
//                 <div></div>
//             </div>
//         </div>
//     );
// }

function Newcard(){
    return(
        <>
        <Card style={{width:"100%"}}>
        <CardHeader>
        <CardTitle>Create project</CardTitle>
        <CardDescription>Deploy your new project in one-click.</CardDescription>
        </CardHeader>
        <CardContent>
            Hey
        </CardContent>
        </Card>
        </>
    )
}
function DialogContainer(){
    return(
        <>
        <Dialog>
        
        <DialogContent>
        <DialogHeader>
        <DialogTitle>Are you absolutely sure?</DialogTitle>
        <DialogDescription>
        This action cannot be undone. This will permanently delete your account
        and remove your data from our servers.
        </DialogDescription>
        </DialogHeader>
        </DialogContent>
        </Dialog>
        </>
    );
}
function DrawerDialogComponent(){
  return(
    <>
    <Drawer>
      <DrawerTrigger asChild>
        <Button>Open Drawer</Button>
      </DrawerTrigger>
      <DrawerContent>
      <div className="mx-auto w-full max-w-sm">
      <DrawerHeader> <DrawerTitle>Details</DrawerTitle></DrawerHeader>
      </div>
      </DrawerContent>
      </Drawer>
    </>
  )
}
function ButtonIcon() {
    const [mode,setmode]= useState(false)
    return (
      <Button variant="outline" size="icon" onClick={()=>{setmode(!mode)}}>
        {mode==false?<Moon className="h-4 w-4" />:<Sun className="h-4 w-4" />}
      </Button>
    )
  }
function MessageBox(){
  return(

  <div style={{display:"block",position:"fixed",bottom:0,width:"100%",height:"20%",overflowY:"scroll",border:"1px solid white"}} className='flex flex-col p-2 justify-between'>
    <div style={{width:"100%"}} className='prompt'>
      Hi
    </div>
    <div className='prompt userprompt'>Divyansh Saraswat &gt;&gt; </div>
  </div>
  );
}
function BreadIcon() {

    return (
      <Button variant="outline" size="icon" className='btnmob'>
        <MenuIcon className="h-10 w-10 " />
      </Button>
    )
  }


  function HomeElement(){
    return(
      <>
      <div className='mainwindow'>
      <BreadIcon/>
      <ButtonIcon/>
      <div className='flex items-center p-5 py-0 text-2xl mobver'>Hi Divyansh! <Image src="/memoji/boys/2.png" width={100} height={100} alt="Memoji"/></div>
      <div className="flex justify-center gap-10 items-center p-5 min-w-full  flex-wrap">
        <div className='flex flex-col justify-center gap-5' style={{minWidth:"60%"}}>
      <Newcard/>
      <Newcard/>
        </div>
    
      
    
      </div>
      <Dialog>
      <DialogTrigger><Button>Add</Button></DialogTrigger>
      <DialogContent>
    <DialogHeader>
      <DialogTitle>Are you absolutely sure?</DialogTitle>
      <DialogDescription>
        This action cannot be undone. This will permanently delete your account
        and remove your data from our servers.
      </DialogDescription>
    </DialogHeader>
  </DialogContent>
      </Dialog>
      <DrawerDialogComponent/>

      

      
      </div>
      </>
    )
  }
  function TableViewData(){
     function getData(): Promise<Payment[]> {
      // Fetch data from your API here.
      return [
        {
          id: "728ed52f",
          mobile: 100,
          status: "pending",
          name:"ABC",
          college:"MNIT Jaipur",
          referral:"ABC123",
          email: "m@example.com",
        },
        {
          id: "728ed52f",
          mobile: 100,
          status: "pending",
          name:"DEF",
          college:"MNIT Jaipur",
          referral:"",
          email: "m@example.com",
        },
       
       
        // ...
      ]
    }
    const data =  getData()
    return(
      <>
      <div className="container mx-auto py-10 mtablecontainer" style={{minWidth:"80vw"}}>
      <DataTable columns={columns} data={data} />
    </div>
      </>
    )
  }
  export default function Dashboard() {
    const [msg,setmsg]= useState(false);
    const [tab,settab] = useState(1);
    function NavigationOptions(){
      let option=['Home','Registrations','Create New Registration'];
      return(
          <div style={{ minWidth:"100%"}}>
          <motion.div className='navchild' style={{borderRadius:"5px",marginBottom:"5px",fontSize:"normal"}} whileHover={{background:"#27272a",cursor:"pointer"}} onClick={()=>{settab(1)}} whileTap={{background:"#27272a"}}>Home</motion.div>
          <motion.div className='navchild' style={{borderRadius:"5px",marginBottom:"5px",fontSize:"normal"}} whileHover={{background:"#27272a",cursor:"pointer"}} onClick={()=>{settab(0)}} whileTap={{background:"#27272a"}}>Registrations</motion.div>
          <motion.div className='navchild' style={{borderRadius:"5px",marginBottom:"5px",fontSize:"normal"}} whileHover={{background:"#27272a",cursor:"pointer"}} whileTap={{background:"#27272a"}}>Create New Registration</motion.div>
          </div>
      );
    }
    return (
        <>
      <div className='pagewindow'>
      <div className="topheader">
      <div className='flex flex-row items-center gap-5 text-xl cursor-pointer'>
      <Image src="/logo.png" width={40} height={40} alt="Memoji"/>
      <div className={myFont.className} style={{overflowX:"clip"}}>SPHINX 2024</div>
      </div>
      <DropdownMenu>
      <DropdownMenuTrigger style={{outline:0}}>
      <Avatar>
        <AvatarImage src="/memoji/boys/2.png" alt="@shadcn" style={{cursor:"pointer",scale:"1.5"}} />
        <AvatarFallback>CN</AvatarFallback>
      </Avatar>
      </DropdownMenuTrigger>
      <DropdownMenuContent>
        <DropdownMenuLabel>Divyansh Saraswat</DropdownMenuLabel>
        <DropdownMenuSeparator />
        <DropdownMenuItem style={{cursor:"pointer"}}>Profile</DropdownMenuItem>
        <DropdownMenuItem style={{cursor:"pointer"}} className="hoveraccount">Log Out</DropdownMenuItem>
      </DropdownMenuContent>
      </DropdownMenu>
      </div>


      <div style={{display:"flex",flexDirection:"row",minWidth:"80%"}}>


      <div className="navbar">
        <NavigationOptions/>
        <motion.div style={{padding:"8px",width:"100%",borderRadius:'5px'}}  className='flex justify-between' onClick={()=>{setmsg(!msg)}} whileHover={{background:"#27272a",cursor:"pointer"}} whileTap={{background:"#27272a",cursor:"pointer"}}><div>Messages</div><div>&gt;</div></motion.div>
      </div>

      {tab==1?<HomeElement/>:<TableViewData/>}
      {msg?<MessageBox/>:null}
      


      </div>
      </div>
      </>
    )
  }
  