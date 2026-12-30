
import type { JSX } from "react/jsx-runtime";
import "./card.css"

interface Props {
  companyName: string;
  ticker: string;
  price: number;
}

const Card : React.FC<Props> = ({companyName, ticker, price}: Props) : JSX.Element => {
  return (
    <div className ="card">
      <div className = "detail">
        <h2>{companyName} ({ticker})</h2>
        <p>${price.toFixed(2)}</p>  
      </div>
      <p className = "info">loren ipsum dolor sit amet</p>
    </div>
    
  )
}

export default Card

