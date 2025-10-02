import React, {useState, useEffect, useRef, useMemo} from 'react'

const Small = (props) => <p>Small comp {props.name}</p>
const hoc = (InputComp) => {
  return (props) => {
    if(true){
      return <InputComp name = "hoc comp" />
    }
    else{
      return <p>blank</p>
    }
  }
}
const WithHOC = hoc(Small);

const App  = (props) =>{ 
    const [users, setUsers] = useState([]);
      const [count, setCount] = useState(0)
      const [color, setColor] = useState('red')
        const [time, setTime] = useState(5000)
    var countRef = useRef(0);


      const obj = { green: 2000, red: 5000, yellow: 1000 };
     
 
    useEffect(() =>{
     var st = setInterval(() =>{ 
         const nextColor  = color  === "red" ? "yellow" : color === "yellow" ? "green" : "red";
         setColor(nextColor );   
         setTime(obj[nextColor]);
     }, time) 
        return () => clearInterval(st)
    }, [color, time]) 

  
  return (
    <> 
 
      <p>{color} - {time}</p>
    </>
    )  
}





export default App