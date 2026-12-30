import "./cardList.css"
import Card from "../Card/card";
import type { JSX } from "react/jsx-runtime";

type Props = {}
const cardList : React.FC<Props> = (props: Props) : JSX.Element => {
  return (
    <div>
    <Card companyName="Apple Inc." ticker="AAPL" price={1000} />
    <Card companyName="Microsoft Corporation" ticker="MSFT" price={200} />
    <Card companyName="Google LLC" ticker="GOOGL" price={1500} />
    </div>
  )
}

export default cardList
