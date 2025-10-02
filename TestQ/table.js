import React, {useState} from 'react'

var data = [{ 	invoice: '1', 	invoiceNumber : 'abc',  date: '11-11-2011', amount: '11', action: 'delete' }, 
            { 	invoice: '2', 	invoiceNumber : 'abc',  date: '11-11-2011', amount: '11', action: 'delete' },
            { 	invoice: '3', 	invoiceNumber : 'abc',  date: '11-11-2011', amount: '11', action: 'delete' },
            { 	invoice: '4', 	invoiceNumber : 'abc',  date: '11-11-2011', amount: '11', action: 'delete' }
]

export default function App() {
    const [inv, setInv] = useState(data);
    const handler= (key) => {
        var filtered = inv.filter(x => x.invoice != key)
        setInv(filtered)
    }    
  return (
    <>
        <div>             
            <table>
                <tr>
                    <th>Invoice</th>
                       <th>InvoiceNumber</th>
                       <th>date</th>
                       <th>Amount</th>
                       <th>Action</th>
                </tr>
                <tbody>
                    {inv.map((item, key) =>{
                        return <tr> <td>{item.invoice}</td>
                            <td>{item.invoiceNumber}</td>
                            <td>{item.date}</td>
                            <td>{item.amount}</td>
                             <button onClick={() => handler(item.invoice)} >{item.action}</button>
                        </tr> 
                    })}
                </tbody>
            </table>
        </div>       
    </>     
  )
}
 