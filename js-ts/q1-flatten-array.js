function flatten(value) {
  return value.flat(Infinity)
}


let arr1 = [1, 2, [8, 9], 8, [[23, 90], 3]]
console.log(flatten(arr1));
